using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using AgriConnect.FarmerServvice.Models;
using System.Configuration; // Web.config කියවීමට
using System.Data.SqlClient;
using BCrypt.Net;
using System.Web.Http.Cors;


namespace AgriConnect.FarmerServvice.Controllers
{
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    [RoutePrefix("api/farmer")]
    public class FarmerController : ApiController
    {
        private string connStr = ConfigurationManager.ConnectionStrings["AgriConnectConn"].ConnectionString;
        [HttpPost]
        [Route("register")]
        public IHttpActionResult RegisterFarmer([FromBody] Farmer farmer)
        {
            if (farmer == null || !ModelState.IsValid)
            {
                return BadRequest("Invalid farmer registration data.");
            }

            if (string.IsNullOrEmpty(farmer.FarmerID))
            {
                farmer.FarmerID = "F-" + Guid.NewGuid().ToString().Substring(0, 5).ToUpper();
            }

            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(farmer.Password);

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "INSERT INTO Farmers (FarmerID, FullName, Email, Password, Phone, Category, Status) VALUES (@FarmerID, @FullName, @Email, @Password, @Phone, @Category, @Status)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@FarmerID", farmer.FarmerID);
                    cmd.Parameters.AddWithValue("@FullName", (object)farmer.FullName ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Email", (object)farmer.Email ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Password", hashedPassword);
                    cmd.Parameters.AddWithValue("@Phone", (object)farmer.ContactNumber ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Category", (object)farmer.Category ?? "General");
                    cmd.Parameters.AddWithValue("@Status", "Active");

                    conn.Open();
                    string checkEmailQuery = "SELECT COUNT(1) FROM Farmers WHERE Email = @Email";
                    using (SqlCommand checkCmd = new SqlCommand(checkEmailQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@Email", farmer.Email);
                        if (Convert.ToInt32(checkCmd.ExecuteScalar()) > 0)
                        {
                            return Content(HttpStatusCode.Conflict, new { success = false, message = "This email is already registered as a Farmer." });
                        }
                    }
                    cmd.ExecuteNonQuery();
                }
            }
            farmer.Password = null;
            return Ok(new
            {
                success = true,
                message = "Farmer registered successfully!",
                data = farmer
            });
        }

        // 2. Farmer Login API
        [HttpPost]
        [Route("login")]
        public IHttpActionResult FarmerLogin([FromBody] FarmerLoginModel credentials)
        {
            if (credentials == null || string.IsNullOrEmpty(credentials.Email) || string.IsNullOrEmpty(credentials.Password))
            {
                return BadRequest("Email and Password are required.");
            }

            bool isValidFarmer = false;
            string dbHashedPassword = string.Empty;
            string dbFarmerId = string.Empty;
            string dbFarmerName = string.Empty;
            string dbStatus = string.Empty;
            bool userExists = false;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT FarmerID, FullName, Password, Status FROM Farmers WHERE Email = @Email";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Email", credentials.Email);

                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            dbFarmerId = reader["FarmerID"] != DBNull.Value ? reader["FarmerID"].ToString() : string.Empty;
                            dbFarmerName = reader["FullName"] != DBNull.Value ? reader["FullName"].ToString() : string.Empty;
                            dbHashedPassword = reader["Password"] != DBNull.Value ? reader["Password"].ToString() : string.Empty;
                            dbStatus = reader["Status"] != DBNull.Value ? reader["Status"].ToString() : "Active";
                            userExists = true;
                        }
                    }
                }
            }

            if (userExists)
            {
                if (dbStatus != "Active")
                {
                    return Content(HttpStatusCode.Forbidden, new { success = false, message = "Your account is suspended." });
                }

                bool isPasswordValid = false;
                try
                {
                    isPasswordValid = BCrypt.Net.BCrypt.Verify(credentials.Password, dbHashedPassword);
                }
                catch
                {
                    isPasswordValid = (credentials.Password == dbHashedPassword);
                }

                if (isPasswordValid)
                {
                    isValidFarmer = true;
                }
            }

            if (isValidFarmer)
            {
                return Ok(new
                {
                    success = true,
                    message = "Farmer login successful!",
                    role = "Farmer",
                    farmerId = dbFarmerId,
                    farmerName = dbFarmerName,
                    token = "farmer-secure-token-xyz"
                });
            }

            return Content(HttpStatusCode.Unauthorized, new { success = false, message = "Invalid farmer credentials." });
        }

        // 3. Submit Supply Request (Without Qty and Date restrictions)
        [HttpPost]
        [Route("supply-request/{farmerId}")]
        public IHttpActionResult SubmitRequest(string farmerId, [FromBody] SupplyRequest request)
        {
            if (request == null || string.IsNullOrEmpty(farmerId) || string.IsNullOrEmpty(request.ItemName))
            {
                return BadRequest("FarmerID and ItemName are required.");
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                // 1. Farmer Existence Check: වෙනත් කෙනෙකුගේ ID එකකින් හෝ නැති ID එකකින් එවීම වැළැක්වීම
                string checkFarmerQuery = "SELECT COUNT(1) FROM Farmers WHERE FarmerID = @FarmerID AND Status = 'Active'";
                using (SqlCommand farmerCmd = new SqlCommand(checkFarmerQuery, conn))
                {
                    farmerCmd.Parameters.AddWithValue("@FarmerID", farmerId);
                    if (Convert.ToInt32(farmerCmd.ExecuteScalar()) == 0)
                    {
                        return Content(HttpStatusCode.Unauthorized, new
                        {
                            success = false,
                            message = "Invalid or inactive Farmer ID."
                        });
                    }
                }

                // 2. Supplier Existence Check: SupplierID එකක් දී ඇත්නම් එම Supplier සිටීදැයි බැලීම
                if (!string.IsNullOrEmpty(request.SupplierID))
                {
                    string checkSupplierQuery = "SELECT COUNT(1) FROM Suppliers WHERE SupplierID = @SupplierID";
                    using (SqlCommand supCmd = new SqlCommand(checkSupplierQuery, conn))
                    {
                        supCmd.Parameters.AddWithValue("@SupplierID", request.SupplierID);
                        if (Convert.ToInt32(supCmd.ExecuteScalar()) == 0)
                        {
                            return BadRequest("The specified Supplier does not exist.");
                        }
                    }
                }

                if (string.IsNullOrEmpty(request.RequestID))
                {
                    request.RequestID = "R-" + Guid.NewGuid().ToString().Substring(0, 5).ToUpper();
                }
                request.FarmerID = farmerId; // Route එකෙන් ආපු නිවැරදි ID එක Assign කිරීම

                string query = "INSERT INTO SupplyRequests (RequestID, FarmerID, SupplierID, ItemName, RequestedQty, DeliveryLocation, PreferredDate, Status) " +
                               "VALUES (@RequestID, @FarmerID, @SupplierID, @ItemName, @RequestedQty, @DeliveryLocation, @PreferredDate, 'Pending')";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@RequestID", request.RequestID);
                    cmd.Parameters.AddWithValue("@FarmerID", farmerId);
                    cmd.Parameters.AddWithValue("@SupplierID", (object)request.SupplierID ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@ItemName", request.ItemName);
                    cmd.Parameters.AddWithValue("@RequestedQty", request.RequestedQty);
                    cmd.Parameters.AddWithValue("@DeliveryLocation", (object)request.DeliveryLocation ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@PreferredDate", (object)request.PreferredDate ?? DBNull.Value);

                    cmd.ExecuteNonQuery();

                    string logQuery = "INSERT INTO SystemLogs (UserID, Action, Description) VALUES (@UserID, @Action, @Description)";
                    using (SqlCommand logCmd = new SqlCommand(logQuery, conn))
                    {
                        logCmd.Parameters.AddWithValue("@UserID", farmerId);
                        logCmd.Parameters.AddWithValue("@Action", "SUBMIT_SUPPLY_REQUEST");
                        logCmd.Parameters.AddWithValue("@Description", $"Farmer {farmerId} created supply request {request.RequestID} for {request.ItemName}.");
                        logCmd.ExecuteNonQuery();
                    }
                }
            }

            return Ok(new
            {
                success = true,
                message = "Supply request sent successfully!",
                data = request
            });
        }

        // 4. Add Crop to Marketplace
        [HttpPost]
        [Route("marketplace/add")]
        public IHttpActionResult AddCropListing([FromBody] CropListing listing)
        {
            if (listing == null || string.IsNullOrEmpty(listing.FarmerID) || string.IsNullOrEmpty(listing.CropName))
            {
                return BadRequest("Invalid listing data. FarmerID and CropName are required.");
            }

            if (string.IsNullOrEmpty(listing.CropID))
            {
                listing.CropID = "CR-" + Guid.NewGuid().ToString().Substring(0, 5).ToUpper();
            }
            string photoPath = string.IsNullOrWhiteSpace(listing.PhotoPath) ? "Images/default-crop.jpg" : listing.PhotoPath.Trim();
            listing.PhotoPath = photoPath;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "INSERT INTO CropListings (CropID, FarmerID, CropName, Quantity, Unit, PricePerUnit,PhotoPath, Status) " +
                               "VALUES (@CropID, @FarmerID, @CropName, @Quantity, @Unit, @PricePerUnit,@PhotoPath, 'Available')";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@CropID", listing.CropID);
                    cmd.Parameters.AddWithValue("@FarmerID", (object)listing.FarmerID ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@CropName", (object)listing.CropName ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Quantity", listing.Quantity);
                    cmd.Parameters.AddWithValue("@Unit", "Kg");
                    cmd.Parameters.AddWithValue("@PricePerUnit", listing.PricePerUnit);
                    cmd.Parameters.AddWithValue("@PhotoPath", photoPath);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            return Ok(new
            {
                success = true,
                message = "Crop listed on marketplace and saved to database successfully!",
                data = listing
            });
        }

        // 5. Get Marketplace Listings
        [HttpGet]
        [Route("marketplace")]
        public IHttpActionResult GetMarketplaceListings()
        {
            var listings = new List<CropListing>();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT c.CropID, c.FarmerID, f.FullName AS FarmerName, c.CropName, c.PricePerUnit, c.Quantity,c.Unit, c.PhotoPath, f.Phone AS ContactNumber " +
                               "FROM CropListings c INNER JOIN Farmers f ON c.FarmerID = f.FarmerID WHERE c.Status = 'Available'";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string dbPhoto = reader["PhotoPath"] != DBNull.Value ? reader["PhotoPath"].ToString() : "";


                            listings.Add(new CropListing
                            {
                                CropID = reader["CropID"] != DBNull.Value ? reader["CropID"].ToString() : "",
                                FarmerID = reader["FarmerID"] != DBNull.Value ? reader["FarmerID"].ToString() : "",
                                FarmerName = reader["FarmerName"] != DBNull.Value ? reader["FarmerName"].ToString() : "",
                                CropName = reader["CropName"] != DBNull.Value ? reader["CropName"].ToString() : "",
                                PricePerUnit = reader["PricePerUnit"] != DBNull.Value ? Convert.ToDecimal(reader["PricePerUnit"]) : 0,
                                Quantity = reader["Quantity"] != DBNull.Value ? Convert.ToInt32(reader["Quantity"]) : 0,
                                ContactNumber = reader["ContactNumber"] != DBNull.Value ? reader["ContactNumber"].ToString() : "",
                                Unit = reader["Unit"] != DBNull.Value ? reader["Unit"].ToString() : "Kg",
                                PhotoPath = string.IsNullOrWhiteSpace(dbPhoto) ? "Images/default-crop.jpg" : dbPhoto
                            });
                        }
                    }
                }
            }

            return Ok(listings);
        }

        // 6. Get Officer Approved Quotations for a Specific Farmer
        [HttpGet]
        [Route("approved-quotations/{farmerId}")]
        public IHttpActionResult GetApprovedQuotationsForFarmer(string farmerId)
        {
            var approvedQuotations = new List<object>();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT q.QuotationID, q.SupplierID, q.RequestID, q.ProposedPrice, q.StockQuantity, q.DeliveryEstimate, q.Status " +
                               "FROM SupplierQuotations q " +
                               "INNER JOIN SupplyRequests r ON q.RequestID = r.RequestID " +
                               "WHERE r.FarmerID = @FarmerID AND q.Status = 'Approved by Officer'";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@FarmerID", farmerId);
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            approvedQuotations.Add(new
                            {
                                QuotationID = reader["QuotationID"].ToString(),
                                SupplierID = reader["SupplierID"].ToString(),
                                RequestID = reader["RequestID"].ToString(),
                                ProposedPrice = Convert.ToDecimal(reader["ProposedPrice"]),
                                StockQuantity = reader["StockQuantity"] != DBNull.Value ? Convert.ToInt32(reader["StockQuantity"]) : 0,
                                DeliveryEstimate = reader["DeliveryEstimate"] != DBNull.Value ? reader["DeliveryEstimate"].ToString() : "",
                                Status = reader["Status"].ToString()
                            });
                        }
                    }
                }
            }

            return Ok(new
            {
                success = true,
                message = "Retrieved approved quotations for the specific farmer successfully.",
                data = approvedQuotations
            });
        }

        // 7. Get All Quotations and Statuses for a Specific Farmer
        [HttpGet]
        [Route("quotations/{farmerId}")]
        public IHttpActionResult GetAllQuotationsForFarmer(string farmerId)
        {
            var farmerQuotations = new List<object>();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT q.QuotationID, q.SupplierID, q.RequestID, q.ProposedPrice, q.StockQuantity, q.DeliveryEstimate, q.Status " +
                       "FROM SupplierQuotations q " +
                       "INNER JOIN SupplyRequests r ON q.RequestID = r.RequestID " +
                       "WHERE r.FarmerID = @FarmerID " +
                       "AND q.Status IN ('Approved by Officer', 'Accepted by Farmer', 'Declined by Farmer')";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@FarmerID", farmerId);
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            farmerQuotations.Add(new
                            {
                                QuotationID = reader["QuotationID"].ToString(),
                                SupplierID = reader["SupplierID"].ToString(),
                                RequestID = reader["RequestID"].ToString(),
                                ProposedPrice = Convert.ToDecimal(reader["ProposedPrice"]),
                                StockQuantity = reader["StockQuantity"] != DBNull.Value ? Convert.ToInt32(reader["StockQuantity"]) : 0,
                                DeliveryEstimate = reader["DeliveryEstimate"] != DBNull.Value ? reader["DeliveryEstimate"].ToString() : "",
                                Status = reader["Status"].ToString()
                            });
                        }
                    }
                }
            }

            return Ok(new
            {
                success = true,
                message = "Retrieved all quotations and their statuses for the farmer successfully.",
                data = farmerQuotations
            });
        }

        // 8. Confirm Quotation by Farmer (Accept) - Guarded Update
        [HttpPut]
        [Route("confirm-quotation/{quotationId}/{farmerId}")]
        public IHttpActionResult ConfirmQuotationByFarmer(string quotationId, string farmerId)
        {
            if (string.IsNullOrEmpty(quotationId) || string.IsNullOrEmpty(farmerId))
            {
                return BadRequest("Quotation ID and Farmer ID are required.");
            }

            int rows = 0;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                using (SqlTransaction tx = conn.BeginTransaction())
                {
                    try
                    {
                        string q1 = "UPDATE q SET q.Status = 'Accepted by Farmer' " +
                                    "FROM SupplierQuotations q INNER JOIN SupplyRequests r ON q.RequestID = r.RequestID " +
                                    "WHERE q.QuotationID = @QuotationID AND r.FarmerID = @FarmerID AND q.Status = 'Approved by Officer'";

                        using (SqlCommand cmd = new SqlCommand(q1, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@QuotationID", quotationId);
                            cmd.Parameters.AddWithValue("@FarmerID", farmerId);
                            rows = cmd.ExecuteNonQuery();
                        }

                        if (rows > 0)
                        {
                            string q2 = "UPDATE SupplyRequests SET Status = 'Order Confirmed' " +
                                        "WHERE RequestID = (SELECT RequestID FROM SupplierQuotations WHERE QuotationID = @QuotationID)";

                            using (SqlCommand cmd2 = new SqlCommand(q2, conn, tx))
                            {
                                cmd2.Parameters.AddWithValue("@QuotationID", quotationId);
                                cmd2.ExecuteNonQuery();
                            }
                            string q3 = "UPDATE SupplierQuotations SET Status = 'Declined by Farmer' " +
                                        "WHERE RequestID = (SELECT RequestID FROM SupplierQuotations WHERE QuotationID = @QuotationID) " +
                                        "AND QuotationID <> @QuotationID " +
                                        "AND Status IN ('Approved by Officer', 'Pending')";

                            using (SqlCommand cmd3 = new SqlCommand(q3, conn, tx))
                            {
                                cmd3.Parameters.AddWithValue("@QuotationID", quotationId);
                                cmd3.ExecuteNonQuery();
                            }
                        }

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
            if (rows == 0)
            {
                return Content(HttpStatusCode.NotFound, new
                {
                    success = false,
                    message = "Quotation not found, not yours, or not waiting for farmer confirmation."
                });
            }

            return Ok(new
            {
                success = true,
                message = "Quotation accepted and confirmed by farmer successfully! Status updated to 'Accepted by Farmer'."
            });
        }

        // 9. Decline Quotation by Farmer (Reject) - Guarded Update
        [HttpPut]
        [Route("decline-quotation/{quotationId}/{farmerId}")]
        public IHttpActionResult DeclineQuotationByFarmer(string quotationId, string farmerId)
        {
            if (string.IsNullOrEmpty(quotationId) || string.IsNullOrEmpty(farmerId))
            {
                return BadRequest("Quotation ID and Farmer ID are required.");
            }

            int rows = 0;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "UPDATE q SET q.Status = 'Declined by Farmer' " +
                               "FROM SupplierQuotations q INNER JOIN SupplyRequests r ON q.RequestID = r.RequestID " +
                               "WHERE q.QuotationID = @QuotationID AND r.FarmerID = @FarmerID AND q.Status = 'Approved by Officer'";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@QuotationID", quotationId);
                    cmd.Parameters.AddWithValue("@FarmerID", farmerId);

                    conn.Open();
                    rows = cmd.ExecuteNonQuery();
                }
            }

            if (rows == 0)
            {
                return Content(HttpStatusCode.NotFound, new
                {
                    success = false,
                    message = "Quotation not found, not yours, or not waiting for farmer confirmation."
                });
            }

            return Ok(new
            {
                success = true,
                message = "Quotation declined by farmer successfully! Status updated to 'Declined by Farmer'."
            });
        }
    }
}
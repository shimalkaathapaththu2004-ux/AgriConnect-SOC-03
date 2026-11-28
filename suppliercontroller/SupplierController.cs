using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using AgriConnect.SupplierrService.Models;
using System.Configuration; //
using System.Data.SqlClient;
using BCrypt.Net;
using System.ComponentModel.DataAnnotations;


namespace AgriConnect.SupplierrService.Controllers
{

    [RoutePrefix("api/supplier")]
    public class SupplierController : ApiController
    {
        private string connStr = ConfigurationManager.ConnectionStrings["AgriConnectConn"].ConnectionString;

        // 1. Get Supplies
        [HttpGet]
        [Route("supplies")]
        public IHttpActionResult GetSupplies()
        {
            var suppliersList = new List<object>();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT SupplierID, CompanyName, Email, Phone, Location, Category, Status FROM Suppliers";
                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    suppliersList.Add(new
                    {
                        SupplierID = reader["SupplierID"].ToString(),
                        CompanyName = reader["CompanyName"].ToString(),
                        Email = reader["Email"].ToString(),
                        Phone = reader["Phone"].ToString(),
                        Location = reader["Location"] != DBNull.Value ? reader["Location"].ToString() : "",
                        Category = reader["Category"] != DBNull.Value ? reader["Category"].ToString() : "",
                        Status = reader["Status"].ToString()
                    });
                }
            }

            return Ok(suppliersList);
        }

        // 2. Get Requests for Specific Supplier
        [HttpGet]
        [Route("requests/{supplierId}")]
        public IHttpActionResult GetRequestsForSupplier(string supplierId)
        {
            var requests = new List<object>();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT RequestID, FarmerID, SupplierID, ItemName, RequestedQty, DeliveryLocation, PreferredDate, Status " +
                               "FROM SupplyRequests WHERE SupplierID = @SupplierID OR SupplierID IS NULL";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@SupplierID", supplierId);
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            requests.Add(new
                            {
                                RequestID = reader["RequestID"].ToString(),
                                FarmerID = reader["FarmerID"].ToString(),
                                SupplierID = reader["SupplierID"] != DBNull.Value ? reader["SupplierID"].ToString() : "",
                                IsOpenRequest = reader["SupplierID"] == DBNull.Value,
                                ItemName = reader["ItemName"].ToString(),
                                Quantity = Convert.ToInt32(reader["RequestedQty"]),
                                Location = reader["DeliveryLocation"] != DBNull.Value ? reader["DeliveryLocation"].ToString() : "",
                                PreferredDate = reader["PreferredDate"] != DBNull.Value ? Convert.ToDateTime(reader["PreferredDate"]).ToString("yyyy-MM-dd") : "",
                                Status = reader["Status"].ToString()
                            });
                        }
                    }
                }
            }

            return Ok(new { success = true, data = requests });
        }

        // 3. Register Supplier
        [HttpPost]
        [Route("register")]
        public IHttpActionResult RegisterSupplier([FromBody] Supplier supplier)
        {
            if (supplier == null || !ModelState.IsValid)
            {
                return BadRequest("Invalid supplier data.");
            }

            if (string.IsNullOrEmpty(supplier.SupplierID))
            {
                supplier.SupplierID = "SUP-" + Guid.NewGuid().ToString().Substring(0, 5).ToUpper();
            }

            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(supplier.Password);

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "INSERT INTO Suppliers (SupplierID, SupplierName, CompanyName, Phone, Password, Email, Location, Category, Status) " +
                               "VALUES (@SupplierID, @SupplierName, @CompanyName, @Phone, @Password, @Email, @Location, @Category, 'Active')";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@SupplierID", supplier.SupplierID);
                cmd.Parameters.AddWithValue("@SupplierName", supplier.SupplierName ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@CompanyName", supplier.CompanyName ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Phone", supplier.Phone ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Password", hashedPassword);
                cmd.Parameters.AddWithValue("@Email", supplier.Email ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Location", supplier.Location ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Category", supplier.Category ?? (object)DBNull.Value);

                conn.Open();
                string checkEmailQuery = "SELECT COUNT(1) FROM Suppliers WHERE Email = @Email";
                using (SqlCommand checkCmd = new SqlCommand(checkEmailQuery, conn))
                {
                    checkCmd.Parameters.AddWithValue("@Email", supplier.Email);
                    if (Convert.ToInt32(checkCmd.ExecuteScalar()) > 0)
                    {
                        return Content(HttpStatusCode.Conflict, new { success = false, message = "This email is already registered as a Supplier." });
                    }
                }
                cmd.ExecuteNonQuery();
            }

            supplier.Password = null; 
            return Ok(new
            {
                success = true,
                message = "Supplier registered successfully with hashed password, location and category!",
                data = supplier
            });
        }

        // 4. Supplier Login
        [HttpPost]
        [Route("login")]
        public IHttpActionResult SupplierLogin([FromBody] SupplierLoginModel credentials)
        {
            if (credentials == null || string.IsNullOrEmpty(credentials.Email) || string.IsNullOrEmpty(credentials.Password))
            {
                return BadRequest("Email and Password are required.");
            }

            bool isValidSupplier = false;
            string dbHashedPassword = string.Empty;
            string dbStatus = string.Empty;
            string dbSupplierId = string.Empty;
            string dbSupplierName = string.Empty;
            bool userExists = false;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT SupplierID,CompanyName, Password, Status FROM Suppliers WHERE Email = @Email";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Email", credentials.Email);

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        dbSupplierId = reader["SupplierID"] != DBNull.Value ? reader["SupplierID"].ToString() : string.Empty;
                        string companyName = reader["CompanyName"] != DBNull.Value ? reader["CompanyName"].ToString() : string.Empty;
                        
                        dbSupplierName = !string.IsNullOrWhiteSpace(companyName) ? companyName : dbSupplierId;
                        dbHashedPassword = reader["Password"] != DBNull.Value ? reader["Password"].ToString() : string.Empty;
                        dbStatus = reader["Status"] != DBNull.Value ? reader["Status"].ToString() : "Active";
                        userExists = true;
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
                    isValidSupplier = true;
                }
            }

            if (isValidSupplier)
            {
                return Ok(new
                {
                    success = true,
                    message = "Supplier login successful!",
                    role = "Supplier",
                    supplierId = dbSupplierId,
                    supplierName = dbSupplierName,

                    token = "supplier-secure-token-xyz"
                });
            }

            return Content(HttpStatusCode.Unauthorized, new { success = false, message = "Invalid supplier credentials." });
        }

        [HttpPost]
        [Route("submit-quotation")]
        public IHttpActionResult SubmitQuotation([FromBody] SupplierQuotation quotation)
        {
            if (quotation == null || string.IsNullOrEmpty(quotation.SupplierID) || string.IsNullOrEmpty(quotation.RequestID))
            {
                return BadRequest("SupplierID and RequestID are required.");
            }

            if (quotation.ProposedPrice <= 0)
            {
                return BadRequest("Proposed price must be greater than 0.");
            }

            if (string.IsNullOrEmpty(quotation.QuotationID))
            {
                quotation.QuotationID = "Q-" + Guid.NewGuid().ToString().Substring(0, 5).ToUpper();
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                
                string checkReqQuery = "SELECT SupplierID FROM SupplyRequests WHERE RequestID = @RequestID";
                using (SqlCommand checkReqCmd = new SqlCommand(checkReqQuery, conn))
                {
                    checkReqCmd.Parameters.AddWithValue("@RequestID", quotation.RequestID);

                    object assignedSupObj = checkReqCmd.ExecuteScalar();
                    if (assignedSupObj == null)
                    {
                        return Content(HttpStatusCode.NotFound, new
                        {
                            success = false,
                            message = "Supply request not found."
                        });
                    }

                    string assignedSupplierId = assignedSupObj != DBNull.Value ? assignedSupObj.ToString() : null;
                    if (!string.IsNullOrEmpty(assignedSupplierId) && assignedSupplierId != quotation.SupplierID)
                    {
                        return Content(HttpStatusCode.Forbidden, new
                        {
                            success = false,
                            message = "This supply request is assigned to another supplier."
                        });
                    }
                }
                
                string checkStatusQuery = "SELECT Status FROM SupplyRequests WHERE RequestID = @RequestID";
                using (SqlCommand checkStatusCmd = new SqlCommand(checkStatusQuery, conn))
                {
                    checkStatusCmd.Parameters.AddWithValue("@RequestID", quotation.RequestID);

                    object reqStatusObj = checkStatusCmd.ExecuteScalar();
                    string reqStatus = reqStatusObj != null && reqStatusObj != DBNull.Value
                        ? reqStatusObj.ToString().Trim()
                        : string.Empty;

                    if (!string.Equals(reqStatus, "Approved by Officer", StringComparison.OrdinalIgnoreCase))
                    {
                        return Content(HttpStatusCode.BadRequest, new
                        {
                            success = false,
                            message = $"Quotations can only be submitted for requests with status 'Approved by Officer' (Current status: '{reqStatus}')."
                        });
                    }
                }

                
                string dupQuery = "SELECT COUNT(1) FROM SupplierQuotations WHERE RequestID = @RequestID AND SupplierID = @SupplierID";
                using (SqlCommand dupCmd = new SqlCommand(dupQuery, conn))
                {
                    dupCmd.Parameters.AddWithValue("@RequestID", quotation.RequestID);
                    dupCmd.Parameters.AddWithValue("@SupplierID", quotation.SupplierID);

                    int alreadyQuoted = Convert.ToInt32(dupCmd.ExecuteScalar());
                    if (alreadyQuoted > 0)
                    {
                        return Content(HttpStatusCode.Conflict, new
                        {
                            success = false,
                            message = "You have already submitted a quotation for this supply request."
                        });
                    }
                }

                
                string insertQuery = "INSERT INTO SupplierQuotations (QuotationID, SupplierID, RequestID, ProposedPrice, StockQuantity, DeliveryEstimate, Status) " +
                                     "VALUES (@QuotationID, @SupplierID, @RequestID, @ProposedPrice, @StockQuantity, @DeliveryEstimate, 'Pending Officer Approval')";

                using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@QuotationID", quotation.QuotationID);
                    cmd.Parameters.AddWithValue("@SupplierID", quotation.SupplierID);
                    cmd.Parameters.AddWithValue("@RequestID", quotation.RequestID);
                    cmd.Parameters.AddWithValue("@ProposedPrice", quotation.ProposedPrice);
                    cmd.Parameters.AddWithValue("@StockQuantity", quotation.StockQuantity);
                    cmd.Parameters.AddWithValue("@DeliveryEstimate", (object)quotation.DeliveryEstimate ?? DBNull.Value);

                    cmd.ExecuteNonQuery();
                }

                string logQuery = "INSERT INTO SystemLogs (UserID, Action, Description) VALUES (@UserID, @Action, @Description)";
                using (SqlCommand logCmd = new SqlCommand(logQuery, conn))
                {
                    logCmd.Parameters.AddWithValue("@UserID", quotation.SupplierID);
                    logCmd.Parameters.AddWithValue("@Action", "SUBMIT_QUOTATION");
                    logCmd.Parameters.AddWithValue("@Description", $"Supplier submitted quotation {quotation.QuotationID} for request {quotation.RequestID}.");
                    logCmd.ExecuteNonQuery();
                }
            }

            return Ok(new
            {
                success = true,
                message = "Quotation submitted successfully!",
                data = quotation
            });
        }

        

        // 6. Get All Quotations and Statuses for a Specific Supplier
        [HttpGet]
        [Route("quotations/{supplierId}")]
        public IHttpActionResult GetQuotationsForSupplier(string supplierId)
        {
            var supplierQuotations = new List<object>();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT QuotationID, SupplierID, RequestID, ProposedPrice, StockQuantity, DeliveryEstimate, Status " +
                               "FROM SupplierQuotations WHERE SupplierID = @SupplierID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@SupplierID", supplierId);
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            supplierQuotations.Add(new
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
                message = "Retrieved quotations for the supplier successfully.",
                data = supplierQuotations
            });
        }

        // 7. Get Inventory for a Specific Supplier (Updated with correct DB columns)
        [HttpGet]
        [Route("inventory/{supplierId}")]
        public IHttpActionResult GetInventoryForSupplier(string supplierId)
        {
            var inventoryList = new List<object>();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT SupplyID, SupplierID, ItemName, Quantity, Unit, Price " +
                               "FROM SupplierInventory WHERE SupplierID = @SupplierID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@SupplierID", supplierId);
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            inventoryList.Add(new
                            {
                                SupplyID = reader["SupplyID"].ToString(),
                                SupplierID = reader["SupplierID"].ToString(),
                                ItemName = reader["ItemName"].ToString(),
                                Quantity = reader["Quantity"] != DBNull.Value ? Convert.ToInt32(reader["Quantity"]) : 0,
                                Unit = reader["Unit"] != DBNull.Value ? reader["Unit"].ToString() : "",
                                Price = reader["Price"] != DBNull.Value ? Convert.ToDecimal(reader["Price"]) : 0
                            });
                        }
                    }
                }
            }

            return Ok(new
            {
                success = true,
                message = "Retrieved inventory successfully.",
                data = inventoryList
            });
        }

        // 8. Add Item to Supplier Inventory (Updated with correct DB columns)
        [HttpPost]
        [Route("inventory/add")]
        public IHttpActionResult AddInventoryItem([FromBody] SupplierInventory inventory)
        {
            if (inventory == null)
            {
                return BadRequest("Invalid inventory data.");
            }

            if (string.IsNullOrEmpty(inventory.SupplyID))
            {
                inventory.SupplyID = "SUPP-" + Guid.NewGuid().ToString().Substring(0, 5).ToUpper();
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "INSERT INTO SupplierInventory (SupplyID, SupplierID, ItemName, Quantity, Unit, Price) " +
                               "VALUES (@SupplyID, @SupplierID, @ItemName, @Quantity, @Unit, @Price)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@SupplyID", inventory.SupplyID);
                    cmd.Parameters.AddWithValue("@SupplierID", inventory.SupplierID);
                    cmd.Parameters.AddWithValue("@ItemName", inventory.ItemName);
                    cmd.Parameters.AddWithValue("@Quantity", inventory.Quantity);
                    cmd.Parameters.AddWithValue("@Unit", inventory.Unit ?? "Kg");
                    cmd.Parameters.AddWithValue("@Price", inventory.Price);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            return Ok(new
            {
                success = true,
                message = "Inventory item added successfully!",
                data = inventory
            });
        }
        // 9. Get Confirmed Orders / Deliveries for Supplier Dashboard
        [HttpGet]
        [Route("deliveries/{supplierId}")]
        public IHttpActionResult GetConfirmedDeliveries(string supplierId)
        {
            var deliveries = new List<object>();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = @"
                    SELECT sr.RequestID, sr.FarmerID, sr.ItemName, sr.RequestedQty,
                           sr.DeliveryLocation, sr.PreferredDate, sr.Status, sq.QuotationID
                    FROM SupplyRequests sr
                    INNER JOIN SupplierQuotations sq ON sr.RequestID = sq.RequestID
                    WHERE sq.SupplierID = @SupplierID
                      AND sq.Status = 'Accepted by Farmer'";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@SupplierID", supplierId);
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            deliveries.Add(new
                            {
                                RequestID = reader["RequestID"].ToString(),
                                QuotationID = reader["QuotationID"].ToString(),
                                FarmerID = reader["FarmerID"].ToString(),
                                ItemName = reader["ItemName"].ToString(),
                                Quantity = Convert.ToInt32(reader["RequestedQty"]),
                                Location = reader["DeliveryLocation"] != DBNull.Value ? reader["DeliveryLocation"].ToString() : "",
                                PreferredDate = reader["PreferredDate"] != DBNull.Value ? Convert.ToDateTime(reader["PreferredDate"]).ToString("yyyy-MM-dd") : "",
                                Status = reader["Status"].ToString()
                            });
                        }
                    }
                }
            }

            return Ok(new { success = true, data = deliveries });
        }

        // 10. Update Delivery Status (Order Confirmed -> Dispatched -> Delivered)
        [HttpPut]
        [Route("delivery-status/{requestId}/{supplierId}")]
        public IHttpActionResult UpdateDeliveryStatus(string requestId, string supplierId, [FromBody] DeliveryStatusRequest body)
        {
            if (body == null || string.IsNullOrWhiteSpace(body.DeliveryStatus))
            {
                return BadRequest("DeliveryStatus is required (e.g., 'Dispatched', 'Delivered').");
            }

            string newStatus = body.DeliveryStatus.Trim();
            if (newStatus != "Dispatched" && newStatus != "In Transit" && newStatus != "Delivered")
            {
                return BadRequest("Invalid status. Allowed values: Dispatched, In Transit, Delivered.");
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string verifyQuery = @"
                    SELECT sr.Status
                    FROM SupplyRequests sr
                    INNER JOIN SupplierQuotations sq ON sr.RequestID = sq.RequestID
                    WHERE sr.RequestID = @RequestID
                      AND sq.SupplierID = @SupplierID
                      AND sq.Status = 'Accepted by Farmer'";

                using (SqlCommand verifyCmd = new SqlCommand(verifyQuery, conn))
                {
                    verifyCmd.Parameters.AddWithValue("@RequestID", requestId);
                    verifyCmd.Parameters.AddWithValue("@SupplierID", supplierId);

                    object currentStatusObj = verifyCmd.ExecuteScalar();
                    if (currentStatusObj == null)
                    {
                        return Content(HttpStatusCode.Forbidden, new
                        {
                            success = false,
                            message = "Confirmed order not found for this supplier."
                        });
                    }

                    string currentStatus = currentStatusObj.ToString();
                    if (currentStatus != "Order Confirmed" && currentStatus != "Dispatched" && currentStatus != "In Transit")
                    {
                        return BadRequest($"Cannot update delivery status from current status '{currentStatus}'.");
                    }
                }

                string updateQuery = "UPDATE SupplyRequests SET Status = @Status WHERE RequestID = @RequestID";
                using (SqlCommand updateCmd = new SqlCommand(updateQuery, conn))
                {
                    updateCmd.Parameters.AddWithValue("@Status", newStatus);
                    updateCmd.Parameters.AddWithValue("@RequestID", requestId);
                    updateCmd.ExecuteNonQuery();
                }

                string logQuery = "INSERT INTO SystemLogs (UserID, Action, Description) VALUES (@UserID, @Action, @Description)";
                using (SqlCommand logCmd = new SqlCommand(logQuery, conn))
                {
                    logCmd.Parameters.AddWithValue("@UserID", supplierId);
                    logCmd.Parameters.AddWithValue("@Action", "UPDATE_DELIVERY_STATUS");
                    logCmd.Parameters.AddWithValue("@Description", $"Supplier {supplierId} updated delivery status of request {requestId} to '{newStatus}'.");
                    logCmd.ExecuteNonQuery();
                }
            }

            return Ok(new
            {
                success = true,
                message = $"Delivery status updated to '{newStatus}' successfully!",
                requestId = requestId,
                status = newStatus
            });
        }
        // 11. Get Regional Supply Request Notifications for a Specific Supplier
        [HttpGet]
        [Route("notifications/{supplierId}")]
        public IHttpActionResult GetRegionalNotifications(string supplierId)
        {
            if (string.IsNullOrWhiteSpace(supplierId))
            {
                return BadRequest("SupplierID is required.");
            }

            var notifications = new List<object>();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = @"
                    SELECT sr.RequestID, sr.FarmerID, sr.ItemName, sr.RequestedQty,
                           sr.DeliveryLocation, sr.PreferredDate, sr.Status, sr.NotifiedAt
                    FROM SupplyRequests sr
                    INNER JOIN Suppliers s 
                        ON LTRIM(RTRIM(LOWER(sr.DeliveryLocation))) = LTRIM(RTRIM(LOWER(s.Location)))
                    WHERE s.SupplierID = @SupplierID
                      AND s.Status = 'Active'
                      AND sr.SupplierID IS NULL
                      AND sr.IsNotified = 1
                    ORDER BY sr.NotifiedAt DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@SupplierID", supplierId);
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string reqId = reader["RequestID"].ToString();
                            string item = reader["ItemName"].ToString();
                            int qty = Convert.ToInt32(reader["RequestedQty"]);
                            string loc = reader["DeliveryLocation"] != DBNull.Value ? reader["DeliveryLocation"].ToString() : "";

                            notifications.Add(new
                            {
                                RequestID = reqId,
                                FarmerID = reader["FarmerID"].ToString(),
                                ItemName = item,
                                Quantity = qty,
                                Location = loc,
                                PreferredDate = reader["PreferredDate"] != DBNull.Value ? Convert.ToDateTime(reader["PreferredDate"]).ToString("yyyy-MM-dd") : "",
                                Status = reader["Status"].ToString(),
                                NotifiedAt = reader["NotifiedAt"] != DBNull.Value ? Convert.ToDateTime(reader["NotifiedAt"]).ToString("yyyy-MM-dd HH:mm") : "",
                                Message = $"New regional supply request {reqId}: {item} (Qty: {qty}) needed in {loc}."
                            });
                        }
                    }
                }
            }

            return Ok(new { success = true, data = notifications });
        }
    }

}
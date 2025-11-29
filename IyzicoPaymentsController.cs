//using System.Globalization;
//using ETicaret.Data;
//using ETicaret.Services.Payments;
//using Iyzipay.Model;
//using Iyzipay.Request;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.Data.SqlClient;

//namespace ETicaret.Controllers
//{
//    [Route("api/payments/iyzico")]
//    [ApiController]
//    public class IyzicoPaymentsController : ControllerBase
//    {
//        private readonly IyzicoCheckoutService _svc;
//        private readonly IyzicoOptionsFactory _optFactory;
//        private readonly DatabaseManager _db;

//        public IyzicoPaymentsController(IyzicoCheckoutService svc, IyzicoOptionsFactory optFactory, DatabaseManager db)
//        { _svc = svc; _optFactory = optFactory; _db = db; }

//        public class StartRequest { public int OrderId { get; set; } public int[]? EnabledInstallments { get; set; } }

//        [Authorize]
//        [HttpPost("start")]
//        public IActionResult Start([FromBody] StartRequest r)
//        {
//            var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1";
//            var (token, html) = _svc.Start(r.OrderId, r.EnabledInstallments, ip);
//            return Ok(new { token, checkoutFormContent = html });
//        }

//        [AllowAnonymous]
//        [HttpPost("callback")]
//        public IActionResult Callback()
//        {
//            var token = Request.Form["token"].FirstOrDefault();
//            if (string.IsNullOrEmpty(token)) return BadRequest();

//            var opts = _optFactory.Create();
//            var req = new RetrieveCheckoutFormRequest { Token = token };
//            var form = CheckoutForm.Retrieve(req, opts); // SENKRON

//            if (form.Status != "success" || form.PaymentStatus != "SUCCESS")
//            {
//                MarkFailed(form, token, "Payment not successful");
//                return Redirect("/payment-result?status=failed");
//            }

//            if (!int.TryParse(form.ConversationId, out var orderId))
//            {
//                MarkFailed(form, token, "Invalid conversationId");
//                return Redirect("/payment-result?status=failed");
//            }

//            var paid = decimal.Parse(form.PaidPrice, CultureInfo.InvariantCulture);

//            decimal dbTotal;
//            using (var conn = _db.GetConnection())
//            {
//                conn.Open();
//                using var cmd = new SqlCommand("SELECT SUM(Quantity*Price) FROM OrderDetails WHERE OrderId=@o", conn);
//                cmd.Parameters.AddWithValue("@o", orderId);
//                var obj = cmd.ExecuteScalar();
//                dbTotal = obj == DBNull.Value ? 0 : Convert.ToDecimal(obj);
//            }
//            if (Math.Round(dbTotal, 2) != Math.Round(paid, 2))
//            {
//                MarkFailed(form, token, $"Amount mismatch paid={paid} db={dbTotal}");
//                return Redirect("/payment-result?status=failed");
//            }

//            using (var conn = _db.GetConnection())
//            {
//                conn.Open();
//                using var tran = conn.BeginTransaction();

//                var upOrder = new SqlCommand("UPDATE Orders SET OrderState='Paid' WHERE Id=@o", conn, tran);
//                upOrder.Parameters.AddWithValue("@o", orderId);
//                upOrder.ExecuteNonQuery();

//                var upPay = new SqlCommand(@"
//                    UPDATE OrderPayments
//                    SET Status='Succeeded', ProviderPaymentId=@pid, RawResponse=@raw
//                    WHERE OrderId=@o AND Gateway='iyzico' AND Token=@t", conn, tran);
//                upPay.Parameters.AddWithValue("@o", orderId);
//                upPay.Parameters.AddWithValue("@pid", form.PaymentId ?? (object)DBNull.Value);
//                upPay.Parameters.AddWithValue("@t", token);
//                upPay.Parameters.AddWithValue("@raw", form.RawResult ?? (object)DBNull.Value);
//                upPay.ExecuteNonQuery();

//                var upStock = new SqlCommand(@"
//                    UPDATE p SET p.Stock = p.Stock - d.Quantity
//                    FROM Products p
//                    JOIN OrderDetails d ON d.ProductId = p.Id
//                    WHERE d.OrderId=@o", conn, tran);
//                upStock.Parameters.AddWithValue("@o", orderId);
//                upStock.ExecuteNonQuery();

//                tran.Commit();
//            }

//            return Redirect("/payment-result?status=success");
//        }

//        private void MarkFailed(CheckoutForm form, string token, string reason)
//        {
//            using var conn = _db.GetConnection();
//            conn.Open();
//            var cmd = new SqlCommand(@"
//                UPDATE OrderPayments SET Status='Failed', RawResponse=@raw
//                WHERE Token=@t AND Gateway='iyzico';", conn);
//            cmd.Parameters.AddWithValue("@t", token);
//            cmd.Parameters.AddWithValue("@raw", (form?.RawResult ?? reason) ?? (object)DBNull.Value);
//            cmd.ExecuteNonQuery();
//        }
//    }
//}

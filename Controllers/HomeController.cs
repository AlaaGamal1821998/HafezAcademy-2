using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Web;
using System.Web.Mvc;

namespace MineMVCApp.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {

            return View();
        }

        public ActionResult About()
        {
            //var client = new RestClient("https://catfact.ninja/fact");

            //var request = new RestRequest("https://catfact.ninja/fact", Method.Get);
            ////request.AddHeader("Cookie", "XSRF-TOKEN=eyJpdiI6IkVpeHJqU3ErMTBrQmJkVzk5STltK3c9PSIsInZhbHVlIjoiM2ROWkhyUE95RWpaWlVuUlZ5ME5WZUZGSXRVRVVEU3NWMjVCYU1yTWtuR1BzRkRoUEdJaUkxdjFZcUdqUnFha3Mvd0EvdldjRWplRFFLam5vcWMrMnNSVkczSmpEK3hOS0pWNlloRU52VEdWMGhIVTN5amQ4T0N0WjdsdXEvVU0iLCJtYWMiOiI1YjlkOGNkODg2MDZkNTA5OWQ0OWQ3MTZiM2Q0MGMzNDU3NGFkMWZjMzA2OTZjYjg2OGMzNDljNDhiODRmM2Q0IiwidGFnIjoiIn0%3D; cat_facts_session=eyJpdiI6InpWNlp3dUM2QWlMbHVrQ3VEakdQcGc9PSIsInZhbHVlIjoiZG9mMGtmQWxkb3ZodDJOYTIrOHExSnpyQWJmb1EwU09UOHhSKzJaYTM5cmhMSVM1MUJ0ejBqK01SVVlxNWhtOXZ5Y0xuSnB0bWdLN0dESTgwUktRYU9MQkkrekNWY0tBSjVZT2NTYUw0K0ZlRzB3MGswcUVZb3dRclhKZXBDZHoiLCJtYWMiOiI3ZjBkZmU0MjAwNGFlMWQxNDllYWY4YWYxMThhMzYyYTNlYTk1NjljODg4ODQyMDkxOGEyMjM1MmIxZTE5NGZiIiwidGFnIjoiIn0%3D");
            //RestResponse response = client.Execute(request);
            //ViewBag.responseData =  response.Content;

            return View();
        }

        public ActionResult Contact()
        {

            ViewBag.Message = "Your contact page.";

            return View();
        }
        [HttpPost]
        public ActionResult CreateHostedCheckOutSession(int orderId, decimal orderAmount, string currency , string description)
        {
            var client = new RestClient("https://banquemisr.gateway.mastercard.com/api/rest/version/65/merchant/HAFEZ_ACAD/session");
            //client.Timeout = -1;
            var request = new RestRequest("https://banquemisr.gateway.mastercard.com/api/rest/version/65/merchant/HAFEZ_ACAD/session", Method.Post);
            // Basic authorization with : "API User Name" and "API User Password"
            request.AddHeader("Authorization", "Basic bWVyY2hhbnQuSEFGRVpfQUNBRDoxZGI1ZTFmZTc3YjkwYmFjZjZiMWZlNTVjOWVlMWZiNg==");
            // Generate a new Order Id
            Guid guid = Guid.NewGuid();
            // Json request string gone into the "body"
            var body = @"{
                    " + "\n" +
                    @"    ""apiOperation"": ""INITIATE_CHECKOUT"",
                    " + "\n" +
                    @"    ""interaction"": {
                    " + "\n" +
                    @"        ""operation"": ""PURCHASE"", ""returnUrl"":""https://www.hafezacademy.com/Default/Index""
                    " + "\n" +
                    @"    },
                    " + "\n" +
                    @"    ""order""      : {
                    " + "\n" +
                    $@"        ""amount""     : ""{orderAmount}"",
                    " + "\n" +
                    $@"        ""currency""   : ""{currency}"",
                    " + "\n" +
                    $@"        ""description"": ""{description}"",
                    " + "\n" +
                    @"        ""id"": " + $"{orderId}" +
                    "\n" +
                    @"    }
                    " + "\n" +
                    @"}";
            request.AddParameter("text/plain", body, ParameterType.RequestBody);
            // Main line to execute the request and receive the response
            RestResponse response = client.Execute(request);
            dynamic json = Newtonsoft.Json.Linq.JObject.Parse(response.Content);
            string successIndicator = json.successIndicator;
            string sessionId = json.session.id;
            Session["SuccessIndicator"] = successIndicator;
            return Json(new { result = sessionId, successIndicator = successIndicator });
        }
        public ActionResult Complete()
        {
            string resultIndicator = Request.QueryString["resultIndicator"];
            string succesIndicator = Session["SuccessIndicator"].ToString();

            if (resultIndicator == succesIndicator)
            {
                ViewBag.processResult = "تمت عملية الدفع بنجاح";
            }
            else
            {
                ViewBag.processResult = "فشلت عملية الدفع";
            }
            return View();
        }
        public ActionResult Error()
        {
            string resultIndicator = Request.QueryString["resultIndicator"];
            string succesIndicator = Session["SuccessIndicator"].ToString();

            if (resultIndicator == succesIndicator)
            {
                ViewBag.processResult = "Success in payment";
            }
            else
            {
                ViewBag.processResult = "Failed payment";
            }
            return View();
        }
    }

}
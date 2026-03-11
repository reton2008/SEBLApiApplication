using Newtonsoft.Json;
using System.ComponentModel;
using System.Net.Http.Headers;
using System.Net;
using System.Text;
using CommonLibrary.Models;

namespace cPointWebService.Middlewares
{
    public enum contentType
    {
        [Description("application/json")]
        json,
        [Description("application/xml")]
        xml
    }

    public static class EnumStringValue
    {
        public static string ToEnumStringValue(this contentType val)
        {
            var field = val.GetType().GetField(val.ToString());
            var customAttributes = field.GetCustomAttributes(typeof(DescriptionAttribute), false);
            if (customAttributes.Length > 0)
            {
                return (customAttributes[0] as DescriptionAttribute).Description;
            }
            else
            {
                return val.ToString();
            }
        }
    }
    public class APIRequest
    {
        public static QueryResult MakeRequest(string requestUrl, string uriData, string bodyData, string contentType, HttpMethod httpMethod)
        {
            QueryResult objResponse = new QueryResult();
            try
            {
                string vFullUrl = requestUrl + uriData;
                using (HttpClient client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromMinutes(4);
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(contentType));
                    if (httpMethod == HttpMethod.Get)
                    {
                        var task = client.GetAsync(vFullUrl).ContinueWith((taskwithresponse) =>
                        {
                            var response = taskwithresponse.Result;
                            var jsonString = response.Content.ReadAsStringAsync();
                            jsonString.Wait();
                            objResponse = JsonConvert.DeserializeObject<QueryResult>(jsonString.Result);
                        });
                        task.Wait();
                    }
                    else if (httpMethod == HttpMethod.Post)
                    {
                        HttpContent contentPost = new StringContent(bodyData, Encoding.UTF8, contentType);

                        var task = client.PostAsync(vFullUrl, contentPost).ContinueWith((taskwithresponse) =>
                        {
                            var response = taskwithresponse.Result;
                            var jsonString = response.Content.ReadAsStringAsync();
                            jsonString.Wait();
                            objResponse = JsonConvert.DeserializeObject<QueryResult>(jsonString.Result);
                        });
                        task.Wait();
                    }
                    return objResponse;
                }
            }
            catch (Exception ex)
            {
                objResponse.status_code = "0";
                objResponse.error_msg = (ex.InnerException != null) ? ex.Message + " :: " + ex.InnerException.Message : ex.Message;
                return objResponse;
            }
        }
        public static QueryResult MakeRequest(string requestUrl, string uriData, string bodyData, string contentType, HttpMethod httpMethod, string headerToken)
        {
            QueryResult objResponse = new QueryResult();
            try
            {
                string vFullUrl = requestUrl + uriData;
                using (HttpClient client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromMinutes(4);
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(contentType));
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", headerToken);
                    if (httpMethod == HttpMethod.Get)
                    {
                        var task = client.GetAsync(vFullUrl).ContinueWith((taskwithresponse) =>
                        {
                            var response = taskwithresponse.Result;
                            var jsonString = response.Content.ReadAsStringAsync();
                            jsonString.Wait();
                            objResponse = JsonConvert.DeserializeObject<QueryResult>(jsonString.Result);
                        });
                        task.Wait();
                    }
                    else if (httpMethod == HttpMethod.Post)
                    {
                        HttpContent contentPost = new StringContent(bodyData, Encoding.UTF8, contentType);
                        var task = client.PostAsync(vFullUrl, contentPost).ContinueWith((taskwithresponse) =>
                        {
                            var response = taskwithresponse.Result;
                            var jsonString = response.Content.ReadAsStringAsync();
                            jsonString.Wait();
                            objResponse = JsonConvert.DeserializeObject<QueryResult>(jsonString.Result);

                        });
                        task.Wait();
                    }
                    return objResponse;
                }
            }
            catch (Exception ex)
            {
                objResponse.status_code = "0";
                objResponse.error_msg = (ex.InnerException != null) ? ex.Message + " :: " + ex.InnerException.Message : ex.Message;
                return objResponse;
            }
        }
    }

    public class CommonAPIFormat
    {
        public static HttpResponseMessage CreateResponse(QueryResult objResponse)
        {
            var vRes = JsonConvert.SerializeObject(objResponse);
            var vResponse = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(vRes, Encoding.UTF8, "application/json")
            };
            return vResponse;
        }
        public static HttpResponseMessage CreateResponseWithDynamic(dynamic objResponse)
        {
            var vRes = JsonConvert.SerializeObject(objResponse);
            var vResponse = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(vRes, Encoding.UTF8, "application/json")
            };
            return vResponse;
        }
        public static HttpResponseMessage CreateResponseWithString(string objResponse)
        {
            var vRes = JsonConvert.SerializeObject(objResponse);
            var vResponse = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(vRes, Encoding.UTF8, "application/json")
            };
            return vResponse;
        }
        public static HttpResponseMessage CreateResponseWithException(QueryResult objResponse, Exception ex)
        {
            objResponse.status_code = "0";
            objResponse.error_msg = ex.InnerException != null ? ex.GetBaseException().Message : ex.Message;
            var vRes = JsonConvert.SerializeObject(objResponse);
            var vResponse = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(vRes, Encoding.UTF8, "application/json")
            };
            return vResponse;
        }
        //public static queryResult CreateAPIResponseWithBizData(queryResult request, dynamic ResponseBizData)
        //{
        //    queryResult objResponse = new queryResult();
        //    objResponse.msg_Response_Status = true;
        //    objResponse.UserId = request.UserId;
        //    objResponse.BranchId = request.BranchId;
        //    objResponse.ResponseDateTime = DateTime.Now.ToString();
        //    objResponse.RequestId = request.RequestId;
        //    objResponse.ResponseBusinessData = JsonConvert.SerializeObject(ResponseBizData);

        //    return objResponse;
        //}
        //[Obsolete(message: "this is obsolete")]
        //public static APIServiceResponse CreateAPIResponseWithBizData(APIServiceRequest request, dynamic ResponseBizData, string message)
        //{
        //    APIServiceResponse objResponse = new APIServiceResponse();
        //    objResponse.ResponseStatus = true;
        //    objResponse.UserId = request.UserId;
        //    objResponse.BranchId = request.BranchId;
        //    objResponse.ResponseDateTime = DateTime.Now.ToString();
        //    objResponse.RequestId = request.RequestId;
        //    objResponse.ResponseBusinessData = JsonConvert.SerializeObject(ResponseBizData);
        //    objResponse.ResponseMessage = message;
        //    return objResponse;
        //}
        //public static APIServiceResponse CreateAPIResponseWithOnlyMsg(APIServiceRequest request, string message)
        //{
        //    APIServiceResponse objResponse = new APIServiceResponse();
        //    objResponse.ResponseStatus = true;
        //    objResponse.UserId = request.UserId;
        //    objResponse.BranchId = request.BranchId;
        //    objResponse.ResponseDateTime = DateTime.Now.ToString();
        //    objResponse.RequestId = request.RequestId;
        //    objResponse.ResponseMessage = message;
        //    return objResponse;
        //}
        //public static APIServiceResponse CreateAPIResponseWithErrorMsg(APIServiceRequest request, string message)
        //{
        //    APIServiceResponse objResponse = new APIServiceResponse();
        //    objResponse.ResponseStatus = false;
        //    objResponse.UserId = request.UserId;
        //    objResponse.BranchId = request.BranchId;
        //    objResponse.ResponseDateTime = DateTime.Now.ToString();
        //    objResponse.RequestId = request.RequestId;
        //    objResponse.ResponseMessage = message;
        //    return objResponse;
        //}
        //public static APIServiceResponse CreateAPIResponseWithErrorMsgAndObject(APIServiceRequest request, dynamic ResponseBizData, string message)
        //{
        //    APIServiceResponse objResponse = new APIServiceResponse();
        //    objResponse.ResponseStatus = false;
        //    objResponse.UserId = request.UserId;
        //    objResponse.BranchId = request.BranchId;
        //    objResponse.ResponseDateTime = DateTime.Now.ToString();
        //    objResponse.RequestId = request.RequestId;
        //    objResponse.ResponseMessage = message;
        //    objResponse.ResponseBusinessData = JsonConvert.SerializeObject(ResponseBizData);
        //    return objResponse;
        //}

        public static QueryResult GetDeserializedRequest(string requestString)
        {
            var requestStringDecoded = (requestString != null) ? System.Convert.FromBase64String(requestString) : null;
            QueryResult request = (requestStringDecoded != null) ? JsonConvert.DeserializeObject<QueryResult>(Encoding.UTF8.GetString(requestStringDecoded)) : new QueryResult();
            return request;
        }
        public static string GetSerializedRequest(QueryResult request)
        {
            string req = JsonConvert.SerializeObject(request);
            byte[] bytes = Encoding.GetEncoding(28591).GetBytes(req);
            string toReturn = System.Convert.ToBase64String(bytes);
            return toReturn;
        }
        //public static HttpResponseMessage CreateResponseExceptionWithDynamic(dynamic objResponse, Exception ex)
        //{
        //    var vRes = JsonConvert.SerializeObject(objResponse);
        //    var vResponse = new HttpResponseMessage(HttpStatusCode.OK)
        //    {
        //        Content = new StringContent(vRes, Encoding.UTF8, "application/json")
        //    };
        //    return vResponse;
        //}
        //public static HttpResponseMessage CreateResponseExceptionWithString(string objResponse, Exception ex)
        //{
        //    var vRes = JsonConvert.SerializeObject(objResponse);
        //    var vResponse = new HttpResponseMessage(HttpStatusCode.OK)
        //    {
        //        Content = new StringContent(vRes, Encoding.UTF8, "application/json")
        //    };
        //    return vResponse;
        //}
    }
}

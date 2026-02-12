namespace Ecom.API.Healper
{
    public class ResponseAPI
    {
        public ResponseAPI(int statusCode, string? message = null)
        {
            this.statusCode = statusCode;
            Message = message?? GetMessageFromStatusCode(statusCode);
        }

        public int statusCode { get; set; }
        public string? Message { get; set; }

        private string GetMessageFromStatusCode(int statusCode)
        {
            return statusCode switch
            {
                200=>"done",
                400=>"Bad Request",
                401=>"UnAuthorized",
                404=>"Not Found resouces",
                500=>"Server Error",
                _=> null!,
            };
        }
    }
}

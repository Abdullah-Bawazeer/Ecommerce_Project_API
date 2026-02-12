namespace Ecom.API.Healper
{
    public class ApiException : ResponseAPI
    {
        public string Deatils;
        public ApiException(int statusCode, string? message = null, string deatils = null) : base(statusCode, message)
        {
            Deatils = deatils;
        }

      
    }
}

namespace APIEventos.Dto
{
    public class ResponseDto<T>
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }
        public IEnumerable<string> ErrorMessages { get; set; }

        public static ResponseDto<T> Failure(string message, IEnumerable<string> errorMessages = null)
        {
            return new ResponseDto<T>
            {
                IsSuccess = false,
                Message = message,
                ErrorMessages = errorMessages
            };
        }

        public static ResponseDto<T> Success(string message, T data)
        {
            return new ResponseDto<T>
            {
                IsSuccess = true,
                Message = message,
                Data = data
            };
        }
    }
}

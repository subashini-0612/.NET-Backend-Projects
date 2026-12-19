namespace Dapper_1
{
    public class ResponseDto
    {
        public object data { get; set; }
        public string message { get; set; }
        public bool status { get; set; }

        public ResponseDto(object _data)
        {
            data = _data;
        }
        public ResponseDto(string _message, bool _status)
        {
            message = _message;
            status = _status;
        }
    }
}

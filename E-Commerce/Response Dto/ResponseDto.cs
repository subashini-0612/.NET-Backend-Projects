namespace ECom.Response_Dto
{
    public class ResponseDto
    {
        public object data {  get; set; }
        public string message { get; set; }
        public bool status {  get; set; }

        public ResponseDto(bool _status, string _message)
        {
            status = _status;

            message = _message;

        }
        public ResponseDto(object _data)
        {
            data = _data;

            
        }
    }
}

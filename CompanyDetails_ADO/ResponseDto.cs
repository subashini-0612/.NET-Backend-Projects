namespace Ado_SP
{
    public class ResponseDto
    {
        public object data { get; set; }
        public bool status { get; set; }
        public string message {  get; set; }

        public ResponseDto(object data_)
        {
            data = data_;
        }

        public ResponseDto(bool status_, string message_)
        {
            status = status_;
            message = message_;
        }
    }
}

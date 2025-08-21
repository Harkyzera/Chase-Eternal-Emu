namespace Common
{
    public class Payload
    {
        private const int ID_OFFSET = 0;
        private const int COMPRESSION_FLAG_OFFSET = 6;
        private const int CONTENT_OFFSET = 7;
        private const int PAYLOAD_HEADER_LENGTH = 7;
                
        public byte[] Data { get; private set; }

        public Payload(byte[] content, short packetId, bool isCompressed)
        {
            var writer = new WRITE_BUFFER();//Data

            writer.WRITE_BUFFER_SHORT(packetId);
            writer.WRITE_BUFFER_INTEGER(content.Length);
            writer.WRITE_BUFFER_BOOLEAN(isCompressed);
            writer.WRITE_BUFFER_ARRAY_BYTES(content);

            Data = new byte[writer.GET_BUFFER().Length];
            Data = writer.GET_BUFFER();
        }

        public Payload(byte[] payload)
        {
            Data = payload;
        }
    }
}
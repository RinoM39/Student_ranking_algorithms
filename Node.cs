namespace Project_Algorithms
{
    public class DataLink
    {
        public AcademicRecord Content { get; set; }
        public DataLink Forward { get; set; }
        public DataLink Backward { get; set; }

        public DataLink(AcademicRecord record)
        {
            this.Content = record;
            this.Forward = null;
            this.Backward = null;
        }
    }
}
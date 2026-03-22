namespace RazorPagesTutor.Models
{
    public class Note
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Content { get; set; }
        public string UserName { get; set; }
        public bool IsReady { get; set; }
        public DateTime CreateDate { get; set; }
    }
}

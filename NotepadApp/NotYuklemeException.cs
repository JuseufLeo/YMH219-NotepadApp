namespace NotepadApp
{
    /// <summary>Not dosyası bozuk olduğu için okunamadığında fırlatılır.</summary>
    public class NotYuklemeException : Exception
    {
        public string YedekDosya { get; }

        public NotYuklemeException(string message, string yedekDosya, Exception inner)
            : base(message, inner)
        {
            YedekDosya = yedekDosya;
        }
    }
}

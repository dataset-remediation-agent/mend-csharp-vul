namespace mend_csharp_vul.cwe502
{
    public class InputHandler
    {
        private InputHandler() { }

        public static string GetUserInput(string data)
        {
            if (data == null)
            {
                return string.Empty;
            }
            return data;
        }
    }
}

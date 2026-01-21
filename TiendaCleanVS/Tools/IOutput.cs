namespace TiendaCleanVS.Tools
{
    public interface IOutput
    {
        public void Print(string data)
        {
            Console.WriteLine(data);
        }
    }
}

namespace SlicerSelector
{
    internal static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            ApplicationConfiguration.Initialize();

            if (args.Length > 0)
            {
                try
                {
                    FileRouter.Open(args[0]);
                }
                catch (Exception exception)
                {
                    MessageBox.Show(exception.Message, "Slicer Selector", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                return;
            }

            Application.Run(new Form1());
        }
    }
}

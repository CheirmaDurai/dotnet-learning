namespace Dispose
{
    class Disposable : IDisposable
    {
        private bool _disposed = false;
        public StreamWriter? _unManagedResource;
        public void Dispose()
        {
            // Clean up resources here
            Console.WriteLine("Resources have been cleaned up.");
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (_disposed)
                return;
            
            if (disposing)
            {
                _unManagedResource?.Dispose();
                _unManagedResource = null;
            }
            
            _disposed = true;
        }
    }

    class Program
    {
        public static void Main(string[] args)
        {
            Disposable? disposable = null;
            
            try
            {
                disposable = new Disposable
                {
                    _unManagedResource = new StreamWriter("../data.txt", true)
                };
                disposable._unManagedResource.WriteLine("Line 1");
                disposable._unManagedResource.WriteLine("Line 2");
            }
            finally
            {
                disposable?.Dispose();
            }
        }
    }
}

using System.Runtime.InteropServices;

namespace Dispose
{
    class Disposable : IDisposable
    {
        private bool _disposed = false;
        public StreamWriter? _managedResource;

        // A pointer to 10 bytes allocated on the unmanaged heap.
        private IntPtr _unmanagedResource = Marshal.AllocHGlobal(10);

        ~Disposable() => Dispose(false);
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
                _managedResource?.Dispose();
                _managedResource = null;
            }

            Marshal.FreeHGlobal(_unmanagedResource);
            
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
                    _managedResource = new StreamWriter("../data.txt", true)
                };
                disposable._managedResource.WriteLine("Line 1");
                disposable._managedResource.WriteLine("Line 2");
            }
            finally
            {
                disposable?.Dispose();
            }
        }
    }
}

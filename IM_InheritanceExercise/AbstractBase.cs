namespace IM_InheritanceExercise
{
    abstract class AbstractBase
    {
        private readonly string _item;

        protected AbstractBase(string item)
        {
            _item = item;
        }

        public abstract void Display();

        protected string GetItem()
        {
            return _item;
        }

        public void DisplayItem()
        {
            Console.WriteLine($"Invoked AbstractBase.DisplayItem {_item}");
        }
    }
}
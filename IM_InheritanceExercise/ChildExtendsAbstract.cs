namespace IM_InheritanceExercise
{
    internal class ChildExtendsAbstract : AbstractBase
    {
        private ChildExtendsAbstract(string item)
            : base(item)
        {
            Console.WriteLine("ChildExtendsAbstract constructor invoked");
        }

        public static ChildExtendsAbstract GetInstance(string item)
        {
            return new ChildExtendsAbstract(item);
        }

        public override void Display()
        {
            Console.WriteLine($"Invoked ChildExtendsAbstract.Display -> AbstractBase.GetItem { GetItem() }");
        }
    }
}
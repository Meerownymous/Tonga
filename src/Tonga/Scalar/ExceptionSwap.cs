using System;
namespace Tonga.Scalar
{
    /// <summary>
    /// If the given function throws an exception of the given type, the exception that the other function makes
    /// from it is thrown instead.
    /// </summary>
    public sealed class ExceptionSwap<Val, ExToSwap, NewEx> : IScalar<Val>
        where ExToSwap : Exception
        where NewEx : Exception, new()
    {
        private readonly Func<Val> value;
        private readonly Func<ExToSwap, NewEx> swap;

        /// <summary>
        /// If the given function throws an exception of the given type, the exception that the other function
        /// makes from it is thrown instead.
        /// </summary>
        public ExceptionSwap(Func<Val> value, Func<ExToSwap, NewEx> swap)
        {
            this.value = value;
            this.swap = swap;
        }

        public Val Value()
        {
            try
            {
                return this.value();
            }
            catch (ExToSwap ex)
            {
                throw swap(ex);
            }
        }
    }

    /// <summary>
    /// If the given function throws an exception of the given type, the exception that the other function makes
    /// from it is thrown instead.
    /// </summary>
    public static class ExceptionSwap
    {
        /// <summary>
        /// If the given function throws an exception of the given type, the exception that the other function
        /// makes from it is thrown instead.
        /// </summary>
        public static ExceptionSwap<Value, ExToSwap, NewEx> _<Value, ExToSwap, NewEx>(
            Func<Value> value, Func<ExToSwap, NewEx> swap
        )
        where ExToSwap : Exception
        where NewEx : Exception, new()
        => new(value, swap);

        /// <summary>
        /// If the given function throws an exception of the given type, the exception that the other function
        /// makes from it is thrown instead.
        /// </summary>
        public static ExceptionSwap<Value, Exception, Exception> _<Value>(
            Func<Value> value, Func<Exception, Exception> swap
        )
        => new(value, swap);

        /// <summary>
        /// If the given function throws, the given exception is thrown instead.
        /// </summary>
        public static ExceptionSwap<Value, Exception, Exception> _<Value>(
            Func<Value> value, Exception swap
        )
        => new(value, _ => swap);
    }
}


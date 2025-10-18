using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharpInsights.Analysis.Helpers
{
    public class LoggerHelperOptions 
    {
        public LogLevel Loglevel { get; set; }
    }

    internal class LoggerHelper : ILogger
    {
        private readonly LoggerHelperOptions _configuration;
        private readonly Stack<object> _scope;

        internal LoggerHelper(LoggerHelperOptions configuration)
        {
            _scope = new Stack<object>();
            _configuration = configuration;
        }

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull
        {
            _scope.Push(state);
            return new ScopeDisposable(() => _scope.Pop());
        }

        public bool IsEnabled(LogLevel logLevel)
        {
            return ((int)logLevel) >= ((int)_configuration.Loglevel);
        }

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            var sbScope = new StringBuilder();
            foreach (var item in _scope) 
            {
                sbScope.Append(item.ToString());
                sbScope.Append('|');
            }

            formatter ??= (state, exception) => exception is not null ? $"{state}\n{exception}" : $"{state}";
            Console.WriteLine("{0} {1}: {2} => {3}", DateTime.Today.ToShortTimeString(), logLevel.ToString(), sbScope, formatter(state, exception));
        }

        private sealed class ScopeDisposable : IDisposable
        {
            private readonly Action _dispose;
            private bool _disposed = false;

            public ScopeDisposable(Action dispose)
            {
                _dispose = dispose;
            }

            public void Dispose()
            {
                if (_disposed) return;

                _disposed = true;
                _dispose();
            }
        }
    }
}

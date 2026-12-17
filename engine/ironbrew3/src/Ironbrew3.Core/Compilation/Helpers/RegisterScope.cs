// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
namespace Ironbrew3.Core.Compilation;

internal readonly struct RegisterScope : IDisposable
{
    private readonly Compiler _self;
    private readonly int _oldTop;

    public RegisterScope(Compiler self)
    {
        _self = self;
        _oldTop = _self.RegisterTop;
    }

    public RegisterScope(Compiler self, int top)
    {
        _self = self;
        _oldTop = _self.RegisterTop;
        _self.RegisterTop = top;
    }
    
    public void Dispose()
    {
        _self.RegisterTop = _oldTop;
    }
}


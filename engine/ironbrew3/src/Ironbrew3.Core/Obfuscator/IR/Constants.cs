// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 

using System.Globalization;
using Ironbrew3.Core.Compilation;
using Ironbrew3.Core.Compilation.IR;

namespace Ironbrew3.Core.Obfuscator.IR;

public abstract class Constant
{
	public bool Removed;
	public string Type = "Unknown";
	public string Value;
	public bool IsTruthful() => false;
	
	public abstract object GetObject();
}

internal class LuaNil : Constant
{
	public new string Type = "Nil";
	public new bool IsTruthful() => false;
	
	public override string ToString() => "nil";
	public override object GetObject() => this;
}

internal class LuaFalse : Constant
{
	public new string Type = "Boolean";
	public new string Value = "False";
	public new bool IsTruthful() => false;
	
	public override string ToString() => "False";
	public override object GetObject() => false;
}

internal class LuaTrue : Constant
{
	public new string Type = "Boolean";
	public new string Value = "True";
	public new bool IsTruthful() => true;
	
	public override string ToString() => "True";
	public override object GetObject() => true;
}

internal class LuaDouble : Constant
{
	public new string Type = "Number";
	public new bool IsTruthful() => true;
	
	public new readonly double Value;

	public LuaDouble(double value)
	{
		// Todo : Find a better fix, tostring(-0) = 0 before
		if (value == 0)
			value = -0d;
		Value = value;
	}

	public override string ToString() => Value.ToString(CultureInfo.InvariantCulture);
	public override object GetObject() => Value;
	
	
}

public sealed class StringRef : Constant
{
	public new string Type = "StringRef";
	public new bool IsTruthful() => true;
	
	public StringRef(int @ref) => Ref = @ref;
	public string GetReference(SoftModule softModule) => softModule.StringList[Ref];

	public override string ToString() => "StringRef";
	public override object GetObject() => this;
	public int Ref { get; }
}

internal class ClosureRef : Constant
{
	public new string Type = "ClosureRef";
	public new bool IsTruthful() => true;
	
	public ClosureRef(int @ref)
	{
		Ref = @ref;
	}
	public SoftPrototype GetReference(SoftModule softModule) => softModule.PrototypeList[Ref];
	
	public override string ToString() => "Closure";
	
	public override object GetObject() => this;
	public int Ref;
}

internal class ImportRef : Constant
{
	public new string Type = "ImportRef";
	public new bool IsTruthful() => true; // uh tf should this be?
	
	public ImportRef(int @ref)
	{
		Ref = @ref;
	}
	public string GetImport(SoftModule softModule)
	{
		var count = Ref >> 30;
		var id0 = count > 0 ? (int)(Ref >> 20) & 1023 : -1;
		var id1 = count > 1 ? (int)(Ref >> 10) & 1023 : -1;
		var id2 = count > 2 ? (int) Ref & 1023 : -1;
		
		return count switch
		{
			1 => $"{softModule.StringList[id0]}",
			2 => $"{softModule.StringList[id0]}['{softModule.StringList[id1]}']",
			3 => $"{softModule.StringList[id0]}['{softModule.StringList[id1]}']['{softModule.StringList[id2]}']",
			_ => "Import"
		};
	}
	
	public override object GetObject() => this;
	public int Ref;
}

internal class LuaTable : Constant
{
	public new string Type = "Table";
	public new bool IsTruthful() => true;
	public LuaTable(List<int> keys)
	{
		Keys = keys;
	}

	public override string ToString() => "Table";
	
	public override object GetObject() => this;
	public List<int> Keys;
}

internal class LuaString : Constant
{
	public new string Type = "String";
	public new bool IsTruthful() => true;
	
	public LuaString(byte[] value)
	{
		Value = value;
	}

	public override string ToString() => "String";
	
	public override object GetObject() => this;
	public new byte[] Value;
}

internal class LuaEncryptedString : Constant
{
	public new string Type = "EncryptedString";
	public new bool IsTruthful() => true;
	public LuaEncryptedString(byte[] value)
	{
		Value = value;
	}

	public override string ToString() => "EncryptedString";
	
	public override object GetObject() => this;
	
	public new byte[] Value;
}
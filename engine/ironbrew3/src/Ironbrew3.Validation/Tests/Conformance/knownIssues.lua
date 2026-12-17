local kSelectedBiomes = {
    ['Mountains'] = true,
    ['Canyons'] = true,
    ['Dunes'] = true,
    ['Arctic'] = true,
    ['Lavaflow'] = true,
    ['Hills'] = true,
    ['Plains'] = true,
    ['Marsh'] = true,
    ['Water'] = true,
}
local result = ""
for k in pairs(kSelectedBiomes) do
    result = result .. k 
end
-- "ArcticDunesCanyonsWaterMountainsHillsLavaflowPlainsMarsh"
-- Will return in incorrect order, might not be possible to fix
assert(result == "ArcticDunesCanyonsWaterMountainsHillsLavaflowPlainsMarsh")

-- Error will always be string with nil due to how the vm works. Won't fix
assert(concat(pcall(function() return '1' .. nil .. '2' end)):match("^false,.*attempt to concatenate nil with string"))

-- namecall is done as obj.Foo(obj, ...)
assert((function()
    local obj = newproxy(true)
    getmetatable(obj).__namecall = function(self, arg) return 42 + arg end
    return obj:Foo(10)
end)() == 52)
assert((function()
    local obj = newproxy(true)
    local t = {}
    setmetatable(t, { __call = function(self1, self2, arg) return 42 + arg end })
    getmetatable(obj).__namecall = t
    return obj:Foo(10, 0)
end)() == 52)

-- Negative zero is not preserved in some rare cases?
assert(tostring(-0) == "-0")

--[[
-- Causes stack overflow, not possible to fix?
function deep (n)
    if n>0 then 
        deep(n-1)
    end
end

deep(200)

-- tailcall not existing
function deep (n) if n>0 then return deep(n-1) else return 101 end end
assert(deep(10000) == 101)
--]]

--[[
-- Tailcall again...
-- Might add?
local function range (i, j)
if i <= j then
  return i, range(i+1, j)
end
end

local abc = string.char(range(0, 255));
]]
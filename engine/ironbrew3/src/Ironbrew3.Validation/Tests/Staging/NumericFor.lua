local n = 200
local x = 1
for i = 1,n do
    x = x + i
end

local y = 1
for i2 = 100, 1, -1 do
    print(i2)
	y = y + i2
end

assert(x == 20101)
assert(y == 5051)
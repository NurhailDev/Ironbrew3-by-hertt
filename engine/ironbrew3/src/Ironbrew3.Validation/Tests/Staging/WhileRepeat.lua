local a = 1
while a ~= 10 do
    a = a + 1
end

assert(a == 10)

local a = 1
repeat
    a = a + 1
until a == 10

assert(a == 10)
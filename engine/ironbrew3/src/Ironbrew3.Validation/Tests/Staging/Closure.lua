assert((function() return 5 end)() == 5)

local value = math.floor(1)

assert((function() value = math.floor(5) return value end)() == 5)
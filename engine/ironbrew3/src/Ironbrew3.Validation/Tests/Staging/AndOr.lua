local a = table.isfrozen({}) 
local b = math.floor(15)
local c = math.floor(25)

assert((a and b) == false, "And case failed")
assert((a or c) == 25, "Or case failed")
assert((a and "Hello World") == false, "And constant case failed")
assert((a or "Goodbye World") == "Goodbye World", "Or constant case failed")
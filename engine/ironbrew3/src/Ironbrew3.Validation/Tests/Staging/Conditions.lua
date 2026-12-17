local a = 5
if a then
    a = a + 4
end
if not a then
    error("Improper condition passed")
end
if a == math.floor(1) then
    error("Improper condition passed")
else
end
if a ~= math.floor(1) then
    a = a + 8
end
if a >= math.floor(1) then
    a = a + 12
end
if a > math.floor(1) then
    a = a + 16
end
if a < math.floor(1) then
    error("Improper condition passed")
end
if a <= math.floor(1) then
    error("Improper condition passed")
end

assert(a == 45, "Condition failure")

local n = 1
for i,v in {1,2,3} do
    n = n * i 
    n = n * v
end

assert(n == 36)

local n2 = 1
for i,v in pairs({6,7,8,9}) do
    n2 = n2 * i 
    n2 = n2 * v
end

assert(n2 == 72576)


local continued, broke
for i = 1, 10 do
    if i == 5 then
        continued = true
        continue
    end
    if i == 8 then
        broke = true
        break
    end
end

assert(continued, "Loop did not hit continue statement")
assert(broke, "Loop did not hit break statement")

for i,v in {3,2,1} do
    if i == 1 then
        assert(v == 3)
    elseif i == 2 then
        assert(v == 2)
    elseif i == 3 then
        assert(v == 1)
    end
end 
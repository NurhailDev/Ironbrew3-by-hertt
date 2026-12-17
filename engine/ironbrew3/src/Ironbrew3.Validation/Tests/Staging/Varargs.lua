local function foo(...)
    assert(select("#", ...) == 4)
    assert(select("#", ..., 1) == 2)
end

foo(5,3,4,2)

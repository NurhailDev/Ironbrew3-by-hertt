local t 
t = {
test = function(p) 
    assert(t == p, 'CALL failed to pass namecall table')
end
}
t:test()
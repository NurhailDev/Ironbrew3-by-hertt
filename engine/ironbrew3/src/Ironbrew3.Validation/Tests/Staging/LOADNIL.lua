local a = 1
assert(a == 1, "LOADN failed in LOADNIL test")
a = nil
assert(a == nil, "LOADNIL did not make correct register nil")

local t = {}
t[1] = 1
local v = t[1]
t["hash"] = 1
local k = t["hash"]
local o = {}
t[t] = o
local n = t[t]

assert(v == 1)
assert(k == 1)
assert(n == o)
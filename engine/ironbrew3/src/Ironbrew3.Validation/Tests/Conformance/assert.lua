if pcall(assert, false) or pcall(function() assert(false) end) then
    error('catastrophic assertion failure') -- surely error() can't be broken
end

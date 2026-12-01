-- 重铸 + 点金
local bag = poe.bind_bag

return function()
    poe.wait(1000)
    poe.select_currency_stash()

    for _, slot in ipairs(bag.selected_slots) do
        local item = poe.read_item(slot)
        local rarity = poe.get_rarity(item)

        if (rarity == "Normal")
        then
            -- 点金
            poe.use_currency("OrbOfBinding", slot)
        elseif (rarity == "Magic")
        then
            -- 重铸石 + 点金
            poe.use_currency("OrbOfScouring", slot)
            poe.use_currency("OrbOfBinding", slot)
        end
    end
end

    

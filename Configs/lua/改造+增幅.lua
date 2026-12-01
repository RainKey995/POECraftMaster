-- 改造 + 增幅
local affixes = poe.bind_affixes
local bag = poe.bind_bag
local required = poe.bind_slider("匹配词缀数量", 1, 2, 1)
local continue_when_match_1 = poe.bind_checkbox("改造石已经有匹配的词缀是否继续使用增幅", false)

return function()
    poe.wait(1000);
    poe.select_currency_stash()

    for _, slot in ipairs(bag.selected_slots) do
        local item = poe.read_item(slot)
        local match_count = poe.count_matching_affixes(item, affixes.target_affixes)
        local rarity = poe.get_rarity(item)

        -- 普通: 蜕变石
        if (rarity == "Normal")
        then
            -- 蜕变石
            poe.use_currency("OrbOfTransmutation", slot)
        -- 魔法: 跳过
        elseif (rarity == "Magic")
        then
            goto craft
        -- 稀有: 重铸 + 蜕变
        elseif (rarity == "Rare")
        then
            poe.use_currency("OrbOfScouring", slot)
            poe.use_currency("OrbOfTransmutation", slot)
        -- 传奇: 跳过
        elseif (rarity == "Unique")
        then
            goto continue
        elseif (rarity == "Unknow")
        then
            goto continue
        end


        ::craft::
        item = poe.read_item(slot)
        match_count = poe.count_matching_affixes(item, affixes.target_affixes)
        
        while(match_count < required)
        do
            poe.use_currency("OrbOfAlteration", slot) -- 改造
            item = poe.read_item(slot)
            match_count = poe.count_matching_affixes(item, affixes.target_affixes)

            if (match_count >= required)
            then
                goto continue
            end

            if (match_count == 1 and continue_when_match_1)
            then
                poe.use_currency("OrbOfAugmentation", slot) -- 增幅 
                item = poe.read_item(slot)
                match_count = poe.count_matching_affixes(item, affixes.target_affixes)
            end
        end

        ::continue::
    end
end
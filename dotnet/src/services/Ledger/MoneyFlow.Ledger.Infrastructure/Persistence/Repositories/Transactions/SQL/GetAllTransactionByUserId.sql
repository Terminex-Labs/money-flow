SELECT
    t.id::text AS "Id",
    t.transaction_type::text AS "TransactionType", -- Дисриминатор (Income/Expense/Transfer)
    t.type_transaction_id::text AS "TypeTransactionId",
    t.amount AS "Amount",
    t.create_at AS "CreateAt",
    t.comment AS "Comment",
    t.account_id::text AS "AccountId",
    t.from_account_id::text AS "FromAccountId",
    t.to_account_id::text AS "ToAccountId"
    
    -- ==========================================
    -- РАСКОММЕНТИРУЙ ЭТО, КОГДА БУДЕШЬ ГОТОВ К ITEMS
    -- ==========================================
    -- , ti.id::text AS "ItemId"
    -- , ti.name AS "ItemName"
    -- , ti.price AS "ItemPrice"
    -- , ti.quantity AS "ItemQuantity"
    
FROM transactions AS t
-- LEFT JOIN transaction_items AS ti ON t.id = ti.transaction_id
WHERE t.user_id = @userId
ORDER BY t.create_at DESC;

-- SELECT
--     t.id::text as "Id",
--     t.type_transaction_id::text as "TypeTransactionId",
--     t.account_id::text as "AccountId",
--     t.amount as "Amount",
--     t.create_at as "CreateAt"
-- FROM transactions as t
-- WHERE t.user_id = @userId
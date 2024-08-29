INSERT INTO sym_trigger 
(trigger_id, source_table_name, channel_id, sync_on_insert, sync_on_update, sync_on_delete, create_time, last_update_time)
VALUES 
('person_trigger', 'person', 'default', 1, 1, 1, GETDATE(), GETDATE());


INSERT INTO sym_trigger_router 
(trigger_id, router_id, initial_load_order, create_time, last_update_time)
VALUES 
('person_trigger', 'remote to hq', 1, GETDATE(), GETDATE());

INSERT INTO sym_router 
(router_id, target_catalog_name, target_schema_name, target_table_name, source_node_group_id, target_node_group_id, sync_on_insert, sync_on_update, sync_on_delete, use_source_catalog_schema, create_time,  last_update_time)
VALUES 
('default', null, null, null, 'remote', 'hq', 1, 1, 1, 1, GETDATE(), GETDATE());

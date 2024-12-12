INSERT INTO sym_channel (channel_id, processing_order, max_batch_size, enabled)
VALUES ('mssql_to_couchdb', 1, 1000, 1);

INSERT INTO sym_trigger (trigger_id, source_table_name, channel_id)
VALUES ('sync_customers', 'customers', 'mssql_to_couchdb');

INSERT INTO sym_router (router_id, source_node_group_id, target_node_group_id)
VALUES ('router_mssql_to_couchdb', 'source', 'target');

INSERT INTO sym_trigger_router (trigger_id, router_id)
VALUES ('sync_customers', 'router_mssql_to_couchdb');

INSERT INTO sym_transform_table
(target_table_name, source_node_group_id, target_node_group_id, transform_id, transform_order)
VALUES ('customers', 'source', 'target', 'transform_to_json', 1);

INSERT INTO sym_transform_column
(transform_id, source_column_name, target_column_name, include_on)
VALUES ('transform_to_json', 'customer_id', '_id', 'insert');

// --------------------------------------------------------------------------
// <copyright file="AdoNetSqlServerMetadata.cs" company="Devart">
//
// Copyright (c) Devart. ALL RIGHTS RESERVED
// Use of the source code is permitted under the license.
// </copyright>
// --------------------------------------------------------------------------

namespace Devart.AI.McpServer.AdoNet.SqlServer
{
  public class AdoNetSqlServerMetadata : AdoNetMetadata
  {
    private const string Tables = "Tables";
    private const string Columns = "Columns";
    private const string IndexColumns = "IndexColumns";
    private const string ForeignKeyColumns = "ForeignKeyColumns";
    private const string Procedures = "Procedures";

    internal const string PrimaryKeys = "PrimaryKeys";
    internal const string PrimaryKeyName = "PK_NAME";
    internal const string PrimaryKeyColumn = "COLUMN_NAME";

    private const string RoutineSchema = "ROUTINE_SCHEMA";
    private const string RoutineName = "ROUTINE_NAME";
    private const string RoutineType = "ROUTINE_TYPE";

    private const string TableSchema = "TABLE_SCHEMA";
    private const string TableName = "TABLE_NAME";
    private const string Remarks = "REMARKS";
    private const string ColumnName = "COLUMN_NAME";
    private const string TypeName = "DATA_TYPE";
    private const string Length = "CHARACTER_MAXIMUM_LENGTH";
    private const string Nullable = "IS_NULLABLE";
    private const string ColumnDefault = "COLUMN_DEFAULT";
    private const string IndexName = "index_name";
    private const string SeqInIndex = "ordinal_position";
    private const string ForeignKey = "ForeignKey";
    private const string ForeignKeyColumn = "Name";
    private const string PkTableOwner = "PKTABLE_OWNER";
    private const string PkTableName = "PKTABLE_NAME";
    private const string PkColumnName = "PKCOLUMN_NAME";
    private const string UpdateRule = "UPDATE_RULE";
    private const string DeleteRule = "DELETE_RULE";

    public override string TablesCollectionName => Tables;

    public override string TablesSchemaName => TableSchema;

    public override MetadataColumn[] TablesColumnsMapping
      => [(TableSchema, McpResources.TablesTool_TableSchema),
          (TableName, McpResources.TablesTool_TableName),
          (Remarks, McpResources.TablesTool_Remarks, false)];

    public override string ColumnsCollectionName => Columns;

    public override MetadataColumn[] ColumnsColumnsMapping
      => [(ColumnName, McpResources.ColumnsTool_ColumnNameHeader),
          (TypeName, McpResources.ColumnsTool_DataTypeHeader),
          (Length, McpResources.ColumnsTool_SizeHeader),
          (Nullable, McpResources.ColumnsTool_NullableHeader),
          (ColumnDefault, McpResources.ColumnsTool_DefaultValueHeader, false),
          (Remarks, McpResources.ColumnsTool_DescriptionHeader, false)];

    public override string[] ColumnsRestrictions(string database, string schema, string tableName)
      => [DatabaseName(database), SchemaName(schema), tableName];

    public override string IndexesCollectionName => IndexColumns;

    public override MetadataColumn[] IndexesColumnsMapping
      => [(IndexName, McpResources.IndexesTool_IndexName),
          (ColumnName, McpResources.IndexesTool_ColumnName),
          (SeqInIndex, McpResources.IndexesTool_OrdinalPosition)];

    public override string[] IndexesRestrictions(string database, string schema, string tableName)
      => [DatabaseName(database), SchemaName(schema), tableName];

    public override string ForeignKeysCollectionName => ForeignKeyColumns;

    public override MetadataColumn[] ForeignKeysColumnsMapping
      => [(ForeignKey, McpResources.ForeignKeysTool_FkNameHeader),
          (ForeignKeyColumn, McpResources.ForeignKeysTool_FkColumnHeader),
          (PkTableOwner, McpResources.ForeignKeysTool_PkSchemaHeader),
          (PkTableName, McpResources.ForeignKeysTool_PkTableHeader),
          (PkColumnName, McpResources.ForeignKeysTool_PkColumnHeader),
          (UpdateRule, McpResources.ForeignKeysTool_UpdateRuleHeader, false),
          (DeleteRule, McpResources.ForeignKeysTool_DeleteRuleHeader, false)];

    public override string[] ForeignKeysRestrictions(string database, string schema, string tableName)
      => [DatabaseName(database), SchemaName(schema), tableName];

    public override string PrimaryKeysCollectionName => PrimaryKeys;

    public override MetadataColumn[] PrimaryKeysColumnsMapping
      => [(PrimaryKeyName, McpResources.PrimaryKeysTool_PkNameHeader),
          (PrimaryKeyColumn, McpResources.PrimaryKeysTool_PkColumnHeader)];

    public override string RoutinesCollectionName => Procedures;

    public override MetadataColumn[] RoutinesColumnsMapping
      => [(RoutineSchema, McpResources.RoutinesTool_ProcedureSchema),
          (RoutineName, McpResources.RoutinesTool_ProcedureName),
          (RoutineType, McpResources.RoutinesTool_ProcedureType),
          (Remarks, McpResources.RoutinesTool_Remarks, false)];
  }
}
// --------------------------------------------------------------------------
// <copyright file="AdoNetSqlServerPrimaryKeysTool.cs" company="Devart">
//
// Copyright (c) Devart. ALL RIGHTS RESERVED
// Use of the source code is permitted under the license.
// </copyright>
// --------------------------------------------------------------------------

using System;
using System.Data;
using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;
using Devart.AI.McpServer.Extensions;
using Devart.AI.McpServer.Interfaces;
using Devart.AI.McpServer.Tools;
using Microsoft.Extensions.DependencyInjection;

namespace Devart.AI.McpServer.AdoNet.SqlServer.Tools
{
  public sealed class AdoNetSqlServerPrimaryKeysTool(McpConfiguration serverConfiguration)
    : PrimaryKeysTool(serverConfiguration)
  {
    protected override async Task<DataTable> GetMetadataTable(
      DbConnection connection,
      string schema,
      string tableName,
      IServiceProvider services,
      CancellationToken cancellationToken)
    {
      var database = services.GetRequiredService<IDatabase>();
      var commandHelper = services.GetRequiredService<ICommandHelper>();
      var formatter = services.GetRequiredService<ISqlFormatter>();

      var sql =
$"""
SELECT
  tc.CONSTRAINT_NAME AS {AdoNetSqlServerMetadata.PrimaryKeyName},
  kcu.COLUMN_NAME    AS {AdoNetSqlServerMetadata.PrimaryKeyColumn}
FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS AS tc
JOIN INFORMATION_SCHEMA.KEY_COLUMN_USAGE AS kcu
  ON  kcu.CONSTRAINT_CATALOG = tc.CONSTRAINT_CATALOG
  AND kcu.CONSTRAINT_SCHEMA  = tc.CONSTRAINT_SCHEMA
  AND kcu.CONSTRAINT_NAME    = tc.CONSTRAINT_NAME
WHERE tc.CONSTRAINT_TYPE = 'PRIMARY KEY'
  AND tc.TABLE_SCHEMA = {formatter.FormatParameterPlaceholder(0)}
  AND tc.TABLE_NAME   = {formatter.FormatParameterPlaceholder(1)}
ORDER BY tc.CONSTRAINT_NAME, kcu.ORDINAL_POSITION
""";

      await using var reader = await database.ExecuteReaderAsync(
        connection,
        sql,
        cmd =>
        {
          commandHelper.AddParameter(cmd, schema);
          commandHelper.AddParameter(cmd, tableName);
        },
        cancellationToken
      ).ConfigureAwait(false);

      return await reader.ToDataTableAsync(AdoNetSqlServerMetadata.PrimaryKeys, cancellationToken).ConfigureAwait(false);
    }
  }
}
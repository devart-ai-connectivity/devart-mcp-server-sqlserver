// --------------------------------------------------------------------------
// <copyright file="AdoNetSqlServerSqlFormatter.cs" company="Devart">
//
// Copyright (c) Devart. ALL RIGHTS RESERVED
// Use of the source code is permitted under the license.
// </copyright>
// --------------------------------------------------------------------------

namespace Devart.AI.McpServer.AdoNet.SqlServer
{
  public sealed class AdoNetSqlServerSqlFormatter : McpSqlFormatter
  {
    public override string FormatParameterPlaceholder(int index) => $"@{FormatParameterName(index)}";

    public override string FormatCallProcedure(string procedureFullName, int parametersCount)
      => $"EXEC {procedureFullName} {FormatPlaceholders(parametersCount)}".TrimEnd();

    public override string FormatCallFunction(string functionFullName, int parametersCount)
      => $"SELECT {functionFullName}({FormatPlaceholders(parametersCount)})";
  }
}
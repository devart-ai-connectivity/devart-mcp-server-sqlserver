// --------------------------------------------------------------------------
// <copyright file="AdoNetSqlServerRunCommand.cs" company="Devart">
//
// Copyright (c) Devart. ALL RIGHTS RESERVED
// Use of the source code is permitted under the license.
// </copyright>
// --------------------------------------------------------------------------

using Devart.AI.McpServer.AdoNet.CommandLine;
using Devart.AI.McpServer.AdoNet.SqlServer.Properties;
using Devart.AI.McpServer.AdoNet.SqlServer.Tools;
using Devart.AI.McpServer.Interfaces;
using Devart.AI.McpServer.Tools;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Devart.AI.McpServer.AdoNet.SqlServer.CommandLine
{
  internal sealed class AdoNetSqlServerRunCommand : AdoNetRunCommand
  {
    protected override void SetupConnectionBuilder(IHostApplicationBuilder builder) => builder.Services.AddSingleton<IConnectionBuilder, AdoNetSqlServerConnectionBuilder>();

    protected override void SetupMetadata(IHostApplicationBuilder builder) => builder.Services.AddSingleton<IMetadata, AdoNetSqlServerMetadata>();

    protected override void SetupSqlFormatter(IHostApplicationBuilder builder) => builder.Services.AddSingleton<ISqlFormatter, AdoNetSqlServerSqlFormatter>();

    protected override void RegisterTools(IMcpServerBuilder serverBuilder, McpConfiguration configuration)
      => serverBuilder.WithTools(
        AdoNetRelationalTools.CreateBuilder(configuration)
        .Add(new AdoNetSqlServerPrimaryKeysTool(configuration))
        .Add(new RoutinesTool(configuration))
          .Build());

    public override string ProductFullName => ProductInfo.ProductFullName;

    public override string ProductId => ProductInfo.ProductId;

    protected override McpAppSettings CreateAppSettings() => new AdoNetSqlServerAppSettings();
  }
}
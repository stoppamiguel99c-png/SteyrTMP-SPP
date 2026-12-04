// Steyr TMP 9x19 para SPT 4.1 (WTT-CommonLib 3): arma base, piezas propias y surtido de Peacekeeper.
using System.Collections.Generic;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Spt.Mod;

namespace SteyrTmp
{
    public record ModMetadata : IModMetadata
    {
        public string ModGuid { get; init; } = "com.miguer33.tmpspp1";
        public string Name { get; init; } = "Steyr TMP & SPP";
        public string Author { get; init; } = "MigueR33";
        public List<string> Contributors { get; init; } = new List<string>();
        public SemanticVersioning.Version Version { get; init; } = new SemanticVersioning.Version("1.0.1");
        public SemanticVersioning.Range SptVersion { get; init; } = new SemanticVersioning.Range("~4.1.0");
        public bool HasPrepatcher { get; init; } = false;
        public List<string> Incompatibilities { get; init; } = new List<string>();
        public Dictionary<string, SemanticVersioning.Range> ModDependencies { get; init; } =
            new Dictionary<string, SemanticVersioning.Range> { { "com.wtt.commonlib", new SemanticVersioning.Range("~3.0.0") } };
        public string Url { get; init; } = "";
        public string License { get; init; } = "MIT";
    }

    [Injectable(TypePriority = OnLoadOrder.Preload + 2)]
    public class SteyrTmpMod : IOnLoad
    {
        readonly WTTServerCommonLib.WTTServerCommonLib wttCommon;
        public SteyrTmpMod(WTTServerCommonLib.WTTServerCommonLib wttCommon) { this.wttCommon = wttCommon; }

        public async Task OnLoadAsync(CancellationToken cancellationToken)
        {
            var asm = Assembly.GetExecutingAssembly();
            await wttCommon.CustomItemServiceExtended.CreateCustomItems(asm);
            await wttCommon.CustomAssortSchemeService.CreateCustomAssortSchemes(asm);
        }
    }
}

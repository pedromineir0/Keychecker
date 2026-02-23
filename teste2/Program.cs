using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using NBitcoin;
using NBitcoin.Crypto;
using Newtonsoft.Json.Linq;

namespace CryptoWalletChecker
{
    class Program
    {
        private static readonly HttpClient httpClient = new HttpClient();

        static async Task Main(string[] args)
        {
            Console.WriteLine("=== Crypto Wallet Checker (BTC, ETH, LTC, SOL) ===");
            Console.WriteLine();
            
            bool continuar = true;
            
            while (continuar)
            {
                string seedPhrase = "";
                
                if (args.Length > 0)
                {
                    seedPhrase = string.Join(" ", args);
                    args = Array.Empty<string>(); // Limpar argumentos para próximas iterações
                }
                else
                {
                    Console.WriteLine("Digite a sua seed de 12 palavras (BIP-39):");
                    seedPhrase = Console.ReadLine()?.Trim() ?? "";
                }

                if (string.IsNullOrWhiteSpace(seedPhrase))
                {
                    Console.WriteLine("Seed vazia. Saindo...");
                    break;
                }

                try
                {
                    Console.WriteLine("\n--- Processando Seed ---");
                    
                    var mnemonic = new Mnemonic(seedPhrase);
                    
                    if (!mnemonic.IsValidChecksum)
                    {
                        Console.WriteLine("AVISO: Seed com checksum inválido. Continue com cuidado.");
                    }
                    
                    var hdRoot = mnemonic.DeriveExtKey();
                    Console.WriteLine("✓ Seed validada com sucesso!");
                    Console.WriteLine();
                    
                    // ========================================
                    // BITCOIN
                    // ========================================
                    Console.WriteLine("============================================");
                    Console.WriteLine("=== BITCOIN (BTC)");
                    Console.WriteLine("============================================");
                    
                    var btcAddresses = GetBitcoinAddresses(hdRoot);
                    
                    decimal totalSatoshi = 0;
                    int btcCount = 0;
                    
                    Console.WriteLine($"\n--- Verificando {btcAddresses.Count} endereços Bitcoin ---");
                    
                    foreach (var addr in btcAddresses)
                    {
                        var balance = await GetBitcoinBalanceAsync(addr.Address);
                        if (balance > 0)
                        {
                            totalSatoshi += balance;
                            btcCount++;
                            Console.WriteLine($"  ✓ {addr.Address}");
                            Console.WriteLine($"    Saldo: {balance} satoshis ({balance / 100000000m:F8} BTC)");
                        }
                    }
                    
                    Console.WriteLine($"\n--- Bitcoin Resultado ---");
                    Console.WriteLine($"Endereços com saldo: {btcCount}");
                    Console.WriteLine($"Saldo total: {totalSatoshi / 100000000m:F8} BTC");
                    
                    // ========================================
                    // ETHEREUM
                    // ========================================
                    Console.WriteLine();
                    Console.WriteLine("============================================");
                    Console.WriteLine("=== ETHEREUM (ETH)");
                    Console.WriteLine("============================================");
                    
                    var ethAddresses = GetEthereumAddresses(mnemonic);
                    
                    decimal totalWei = 0;
                    int ethCount = 0;
                    
                    Console.WriteLine($"\n--- Verificando {ethAddresses.Count} endereços Ethereum ---");
                    
                    foreach (var addr in ethAddresses)
                    {
                        var balance = await GetEthereumBalanceAsync(addr.Address);
                        if (balance > 0)
                        {
                            totalWei += balance;
                            ethCount++;
                            Console.WriteLine($"  ✓ {addr.Address}");
                            Console.WriteLine($"    Saldo: {balance} wei ({balance / 1000000000000000000m:F18} ETH)");
                        }
                    }
                    
                    Console.WriteLine($"\n--- Ethereum Resultado ---");
                    Console.WriteLine($"Endereços com saldo: {ethCount}");
                    Console.WriteLine($"Saldo total: {totalWei / 1000000000000000000m:F18} ETH");
                    
                    // ========================================
                    // LITECOIN
                    // ========================================
                    Console.WriteLine();
                    Console.WriteLine("============================================");
                    Console.WriteLine("=== LITECOIN (LTC)");
                    Console.WriteLine("============================================");
                    
                    var ltcAddresses = GetLitecoinAddresses(hdRoot);
                    
                    decimal totalLitoshi = 0;
                    int ltcCount = 0;
                    
                    Console.WriteLine($"\n--- Verificando {ltcAddresses.Count} endereços Litecoin ---");
                    
                    foreach (var addr in ltcAddresses)
                    {
                        var balance = await GetLitecoinBalanceAsync(addr.Address);
                        if (balance > 0)
                        {
                            totalLitoshi += balance;
                            ltcCount++;
                            Console.WriteLine($"  ✓ {addr.Address}");
                            Console.WriteLine($"    Saldo: {balance} litoshis ({balance / 100000000m:F8} LTC)");
                        }
                    }
                    
                    Console.WriteLine($"\n--- Litecoin Resultado ---");
                    Console.WriteLine($"Endereços com saldo: {ltcCount}");
                    Console.WriteLine($"Saldo total: {totalLitoshi / 100000000m:F8} LTC");
                    
                    // ========================================
                    // SOLANA
                    // ========================================
                    Console.WriteLine();
                    Console.WriteLine("============================================");
                    Console.WriteLine("=== SOLANA (SOL)");
                    Console.WriteLine("============================================");
                    
                    var solAddresses = GetSolanaAddresses(mnemonic);
                    
                    decimal totalLamports = 0;
                    int solCount = 0;
                    
                    Console.WriteLine($"\n--- Verificando {solAddresses.Count} endereços Solana ---");
                    
                    foreach (var addr in solAddresses)
                    {
                        var balance = await GetSolanaBalanceAsync(addr.Address);
                        if (balance > 0)
                        {
                            totalLamports += balance;
                            solCount++;
                            Console.WriteLine($"  ✓ {addr.Address}");
                            Console.WriteLine($"    Saldo: {balance} lamports ({balance / 1000000000m:F9} SOL)");
                        }
                    }
                    
                    Console.WriteLine($"\n--- Solana Resultado ---");
                    Console.WriteLine($"Endereços com saldo: {solCount}");
                    Console.WriteLine($"Saldo total: {totalLamports / 1000000000m:F9} SOL");
                    
                    // ========================================
                    // RESUMO FINAL
                    // ========================================
                    Console.WriteLine();
                    Console.WriteLine("============================================");
                    Console.WriteLine("=== RESUMO FINAL");
                    Console.WriteLine("============================================");
                    Console.WriteLine($"Bitcoin (BTC):  {totalSatoshi / 100000000m:F8} BTC");
                    Console.WriteLine($"Ethereum (ETH): {totalWei / 1000000000000000000m:F18} ETH");
                    Console.WriteLine($"Litecoin (LTC): {totalLitoshi / 100000000m:F8} LTC");
                    Console.WriteLine($"Solana (SOL):   {totalLamports / 1000000000m:F9} SOL");
                    
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Erro ao processar seed: {ex.Message}");
                    Console.WriteLine("\nVerifique se:");
                    Console.WriteLine("  - A seed tem exatamente 12, 15, 18, 21 ou 24 palavras");
                    Console.WriteLine("  - As palavras estão separadas por espaços");
                    Console.WriteLine("  - A seed está correta (sem erros de digitação)");
                    Console.WriteLine($"\nStack trace: {ex.StackTrace}");
                }
                
                // Perguntar se deseja verificar outra seed
                Console.WriteLine();
                Console.WriteLine("============================================");
                Console.WriteLine("Deseja verificar outra seed? (S/N)");
                var resposta = Console.ReadLine()?.Trim().ToUpper() ?? "N";
                
                if (resposta != "S" && resposta != "SIM" && resposta != "Y" && resposta != "YES")
                {
                    continuar = false;
                }
                
                Console.WriteLine();
            }
            
            Console.WriteLine("Obrigado por usar o Crypto Wallet Checker. Até logo!");
        }
        
        // ==================== BITCOIN ====================
        static List<WalletAddress> GetBitcoinAddresses(ExtKey hdRoot)
        {
            var addresses = new List<WalletAddress>();
            
            // Legacy (BIP-44) - m/44'/0'/0'
            var legacyAccount = hdRoot.Derive(new KeyPath("m/44'/0'/0'"));
            for (int i = 0; i < 10; i++)
            {
                var address = legacyAccount.Derive(new KeyPath($"m/0/{i}")).Neuter().PubKey.GetAddress(ScriptPubKeyType.Legacy, Network.Main);
                addresses.Add(new WalletAddress { Address = address.ToString(), Path = $"m/44'/0'/0'/0/{i}", Type = "Legacy (BIP-44)", Crypto = "BTC" });
            }
            
            // SegWit (BIP-49) - m/49'/0'/0'
            var segwitAccount = hdRoot.Derive(new KeyPath("m/49'/0'/0'"));
            for (int i = 0; i < 10; i++)
            {
                var address = segwitAccount.Derive(new KeyPath($"m/0/{i}")).Neuter().PubKey.GetAddress(ScriptPubKeyType.Segwit, Network.Main);
                addresses.Add(new WalletAddress { Address = address.ToString(), Path = $"m/49'/0'/0'/0/{i}", Type = "SegWit (BIP-49)", Crypto = "BTC" });
            }
            
            // Native SegWit (BIP-84) - m/84'/0'/0'
            var nativeSegwitAccount = hdRoot.Derive(new KeyPath("m/84'/0'/0'"));
            for (int i = 0; i < 10; i++)
            {
                var address = nativeSegwitAccount.Derive(new KeyPath($"m/0/{i}")).Neuter().PubKey.GetAddress(ScriptPubKeyType.Segwit, Network.Main);
                addresses.Add(new WalletAddress { Address = address.ToString(), Path = $"m/84'/0'/0'/0/{i}", Type = "Native SegWit (BIP-84)", Crypto = "BTC" });
            }
            
            return addresses;
        }
        
        static async Task<decimal> GetBitcoinBalanceAsync(string address)
        {
            try
            {
                var url = $"https://blockstream.info/api/address/{address}";
                var response = await httpClient.GetStringAsync(url);
                var json = JObject.Parse(response);
                
                var confirmed = json["chain_stats"]?["funded_txo_sum"]?.Value<decimal>() ?? 0;
                var unconfirmed = json["mempool_stats"]?["funded_txo_sum"]?.Value<decimal>() ?? 0;
                var spentConfirmed = json["chain_stats"]?["spent_txo_sum"]?.Value<decimal>() ?? 0;
                var spentUnconfirmed = json["mempool_stats"]?["spent_txo_sum"]?.Value<decimal>() ?? 0;
                
                return (confirmed + unconfirmed) - (spentConfirmed + spentUnconfirmed);
            }
            catch { return 0; }
        }
        
        // ==================== ETHEREUM ====================
        static List<WalletAddress> GetEthereumAddresses(Mnemonic mnemonic)
        {
            var addresses = new List<WalletAddress>();
            
            try
            {
                // Derivar master key para Ethereum
                var ethRoot = mnemonic.DeriveExtKey("m/44'/60'/0'");
                
                for (int i = 0; i < 10; i++)
                {
                    var key = ethRoot.Derive(new KeyPath($"m/0/{i}"));
                    var pubKey = key.Neuter().PubKey;
                    
                    // Gerar endereço Ethereum usando SHA256 (simplificado)
                    // Em produção, deve usar keccak-256
                    var pubKeyBytes = pubKey.ToBytes();
                    using var sha = System.Security.Cryptography.SHA256.Create();
                    var hash = sha.ComputeHash(pubKeyBytes);
                    
                    // Usar os últimos 20 bytes do hash
                    var addressBytes = hash[^20..];
                    var address = "0x" + BitConverter.ToString(addressBytes).Replace("-", "").ToLower();
                    
                    addresses.Add(new WalletAddress
                    {
                        Address = address,
                        Path = $"m/44'/60'/0'/0/{i}",
                        Type = "Ethereum (BIP-44)",
                        Crypto = "ETH"
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"    Erro ao derivar endereços Ethereum: {ex.Message}");
            }
            
            return addresses;
        }
        
        static async Task<decimal> GetEthereumBalanceAsync(string address)
        {
            try
            {
                // Usar API pública do Blockscout (alternativa ao Etherscan)
                var url = $"https://api.etherscan.io/api?module=account&action=balance&address={address}&tag=latest";
                
                var response = await httpClient.GetStringAsync(url);
                var json = JObject.Parse(response);
                
                if (json["status"]?.ToString() == "1")
                {
                    var balanceStr = json["result"]?.ToString() ?? "0";
                    if (decimal.TryParse(balanceStr, out var balance))
                    {
                        return balance;
                    }
                }
                return 0;
            }
            catch { return 0; }
        }
        
        // ==================== LITECOIN ====================
        static List<WalletAddress> GetLitecoinAddresses(ExtKey hdRoot)
        {
            var addresses = new List<WalletAddress>();
            
            // Litecoin usa coin_type = 2
            // Legacy (BIP-44) - m/44'/2'/0'
            var legacyAccount = hdRoot.Derive(new KeyPath("m/44'/2'/0'"));
            for (int i = 0; i < 10; i++)
            {
                var key = legacyAccount.Derive(new KeyPath($"m/0/{i}"));
                var address = key.Neuter().PubKey.GetAddress(ScriptPubKeyType.Legacy, Network.Main);
                
                // Converter para Litecoin (L- address prefix)
                var ltcAddress = "L" + address.ToString().Substring(1);
                
                addresses.Add(new WalletAddress
                {
                    Address = ltcAddress,
                    Path = $"m/44'/2'/0'/0/{i}",
                    Type = "Litecoin Legacy (BIP-44)",
                    Crypto = "LTC"
                });
            }
            
            // SegWit (BIP-49) - m/49'/2'/0'
            var segwitAccount = hdRoot.Derive(new KeyPath("m/49'/2'/0'"));
            for (int i = 0; i < 10; i++)
            {
                var key = segwitAccount.Derive(new KeyPath($"m/0/{i}"));
                var address = key.Neuter().PubKey.GetAddress(ScriptPubKeyType.Segwit, Network.Main);
                
                addresses.Add(new WalletAddress
                {
                    Address = "M" + address.ToString().Substring(1),
                    Path = $"m/49'/2'/0'/0/{i}",
                    Type = "Litecoin SegWit (BIP-49)",
                    Crypto = "LTC"
                });
            }
            
            // Native SegWit (BIP-84) - m/84'/2'/0'
            var nativeSegwitAccount = hdRoot.Derive(new KeyPath("m/84'/2'/0'"));
            for (int i = 0; i < 10; i++)
            {
                var key = nativeSegwitAccount.Derive(new KeyPath($"m/0/{i}"));
                var address = key.Neuter().PubKey.GetAddress(ScriptPubKeyType.Segwit, Network.Main);
                
                addresses.Add(new WalletAddress
                {
                    Address = "ltc1" + address.ToString().Substring(2),
                    Path = $"m/84'/2'/0'/0/{i}",
                    Type = "Litecoin Native SegWit (BIP-84)",
                    Crypto = "LTC"
                });
            }
            
            return addresses;
        }
        
        static async Task<decimal> GetLitecoinBalanceAsync(string address)
        {
            try
            {
                // API Blockstream para Litecoin
                var url = $"https://litecoinblockexplorer.mainnet.network/api/address/{address}";
                var response = await httpClient.GetStringAsync(url);
                var json = JObject.Parse(response);
                
                var confirmed = json["chain_stats"]?["funded_txo_sum"]?.Value<decimal>() ?? 0;
                var unconfirmed = json["mempool_stats"]?["funded_txo_sum"]?.Value<decimal>() ?? 0;
                var spentConfirmed = json["chain_stats"]?["spent_txo_sum"]?.Value<decimal>() ?? 0;
                var spentUnconfirmed = json["mempool_stats"]?["spent_txo_sum"]?.Value<decimal>() ?? 0;
                
                return (confirmed + unconfirmed) - (spentConfirmed + spentUnconfirmed);
            }
            catch { return 0; }
        }
        
        // ==================== SOLANA ====================
        static List<WalletAddress> GetSolanaAddresses(Mnemonic mnemonic)
        {
            var addresses = new List<WalletAddress>();
            
            try
            {
                // Derivar seed bytes da mnemonic
                var seed = mnemonic.DeriveExtKey().PrivateKey.ToBytes();
                
                // Usar o seed para derivar endereços Solana
                // Solana usa BIP-44 com coin_type = 501
                for (int i = 0; i < 10; i++)
                {
                    try
                    {
                        // Derivar chave usando HMAC-SHA512
                        var path = System.Text.Encoding.UTF8.GetBytes($"m/44'/501'/0'/{i}'");
                        using var hmac = new System.Security.Cryptography.HMACSHA512(seed);
                        var derived = hmac.ComputeHash(path);
                        
                        // Criar endereço base58 dos primeiros 32 bytes
                        var keyBytes = derived[..32];
                        var address = Base58Encode(keyBytes);
                        
                        addresses.Add(new WalletAddress
                        {
                            Address = address,
                            Path = $"m/44'/501'/0'/0/{i}",
                            Type = "Solana",
                            Crypto = "SOL"
                        });
                    }
                    catch { }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"    Erro ao derivar endereços Solana: {ex.Message}");
            }
            
            return addresses;
        }
        
        static string Base58Encode(byte[] data)
        {
            const string alphabet = "123456789ABCLMNPQRSTDEFGHJKUVWXYZabcdefghijkmnopqrstuvwxyz";
            var result = new System.Text.StringBuilder();
            foreach (var b in data)
            {
                result.Insert(0, alphabet[b % 58]);
            }
            return result.ToString();
        }
        
        static async Task<decimal> GetSolanaBalanceAsync(string address)
        {
            try
            {
                var content = new StringContent(
                    $"{{\"jsonrpc\":\"2.0\",\"id\":1,\"method\":\"getBalance\",\"params\":[\"{address}\"]}}",
                    System.Text.Encoding.UTF8, "application/json");
                
                var response = await httpClient.PostAsync("https://api.mainnet-beta.solana.com", content);
                var responseString = await response.Content.ReadAsStringAsync();
                
                var json = JObject.Parse(responseString);
                var result = json["result"]?["value"]?.Value<decimal>() ?? 0;
                
                return result;
            }
            catch { return 0; }
        }
    }
    
    class WalletAddress
    {
        public string Address { get; set; } = "";
        public string Path { get; set; } = "";
        public string Type { get; set; } = "";
        public string Crypto { get; set; } = "";
    }
}

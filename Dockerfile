# ビルドステージ
# アーキテクチャ: マルチステージビルドを使用してビルド環境と実行環境を分離
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# ソリューションファイルがある場合はコピーするが、今回はプロジェクトファイルを直接コピーして復元
COPY ["Minimal9/Minimal9.csproj", "Minimal9/"]
RUN dotnet restore "Minimal9/Minimal9.csproj"

# 全てのソースコードをコピーしてビルド
COPY . .
WORKDIR "/src/Minimal9"
RUN dotnet build "Minimal9.csproj" -c Release -o /app/build

# パブリッシュステージ
# アプリケーションを単一の実行可能ファイルなどに最適化して出力
FROM build AS publish
RUN dotnet publish "Minimal9.csproj" -c Release -o /app/publish /p:UseAppHost=false

# 実行環境ステージ
# 最終的なイメージサイズを抑えるために、軽量なASP.NET Coreランタイムイメージを使用
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
EXPOSE 80

# パブリッシュされたアプリケーションをコピー
COPY --from=publish /app/publish .

# コンテナ起動時のエントリーポイントを設定
ENTRYPOINT ["dotnet", "Minimal9.dll"]
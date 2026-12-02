RELEASE_DIR=release_$(date +%s)

mkdir $RELEASE_DIR

prepare_server_release() {
    if dotnet publish -c Release -r $1 --self-contained true NetBloxServer >> /dev/null; then
        mkdir $RELEASE_DIR/NetBloxServer-$1
        cp -r NetBloxServer/bin/Release/net10.0/$1/publish/* $RELEASE_DIR/NetBloxServer-$1 >> /dev/null
        cd $RELEASE_DIR/NetBloxServer-$1
        zip -r ../../$RELEASE_DIR/NetBloxServer-$2-selfcontained.zip . >> /dev/null
        cd ../..
        rm -rf $RELEASE_DIR/NetBloxServer-$1
        echo prepared server $1
    else
        echo you failed server $1
        exit 1
    fi 
}
prepare_client_release() {
    if dotnet publish -c Release -r $1 --self-contained true NetBloxClient >> /dev/null; then
        mkdir $RELEASE_DIR/NetBloxClient-$1
        cp -r NetBloxClient/bin/Release/net10.0/$1/publish/* $RELEASE_DIR/NetBloxClient-$1 >> /dev/null
        cd $RELEASE_DIR/NetBloxClient-$1
        zip -r ../../$RELEASE_DIR/NetBloxClient-$2-selfcontained.zip . >> /dev/null
        cd ../..
        rm -rf $RELEASE_DIR/NetBloxClient-$1
        echo prepared client $1
    else
        echo you failed client $1
        exit 1
    fi 
}

# raylib_cs does not include raylib for windows on arm or linux of arm for literally no reason

prepare_server_release linux-x64 linux-x64
prepare_server_release osx-x64 macos-x64
prepare_server_release osx-arm64 macos-arm64
prepare_server_release win-x64 win-x64

prepare_client_release linux-x64 linux-x64
prepare_client_release osx-x64 macos-x64
prepare_client_release osx-arm64 macos-arm64
prepare_client_release win-x64 win-x64

echo all done!
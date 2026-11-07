using UnityEditor;
using UnityEngine;
public sealed class CozyAudioImporter:AssetPostprocessor {
 void OnPreprocessAudio(){
  if(!assetPath.StartsWith("Assets/Resources/CozyAudio/"))return;
  var a=(AudioImporter)assetImporter;bool music=assetPath.EndsWith("CozyGardenLoop.wav");
  a.forceToMono=!music;a.loadInBackground=false;
  var settings=a.defaultSampleSettings;settings.preloadAudioData=!music;
  settings.loadType=music?AudioClipLoadType.Streaming:AudioClipLoadType.DecompressOnLoad;
  // PCM preserves exact loop boundaries; streaming keeps the long track out of RAM.
  settings.compressionFormat=AudioCompressionFormat.PCM;
  settings.sampleRateSetting=AudioSampleRateSetting.PreserveSampleRate;
  a.defaultSampleSettings=settings;
 }
}

package fr.roy.obsusb;

import android.content.*;
import android.database.Cursor;
import android.net.Uri;
import android.os.*;
import android.os.storage.*;
import android.provider.*;
import java.io.*;
import java.util.*;

/** Public DCIM/Camera, removable storage first, with the same fallback on the phone. */
public final class VideoDestination {
    public Uri uri; public ParcelFileDescriptor fd; public boolean pending; public String label;
    private static boolean mounted(StorageVolume v){return Environment.MEDIA_MOUNTED.equals(v.getState());}
    public static StorageVolume removable(Context c){for(StorageVolume v:((StorageManager)c.getSystemService(Context.STORAGE_SERVICE)).getStorageVolumes())if(v.isRemovable()&&mounted(v))return v;return null;}
    private static Uri grantedTree(Context c,String volume){
        for(UriPermission p:c.getContentResolver().getPersistedUriPermissions())if(p.isWritePermission())try{
            String id=DocumentsContract.getTreeDocumentId(p.getUri());String[] parts=id.split(":",2);
            String path=parts.length>1?parts[1]:"";
            if(parts[0].equalsIgnoreCase(volume)&&(path.isEmpty()||path.equals("DCIM")||path.equals("DCIM/Camera")))return p.getUri();
        }catch(Exception e){ErrorsR8.log(c,e.toString());}return null;
    }
    public static Intent sdAccess(Context c){StorageVolume v=removable(c);if(Build.VERSION.SDK_INT>=29||v==null||grantedTree(c,v.getUuid())!=null)return null;return v.createAccessIntent(Environment.DIRECTORY_DCIM);}
    private static Uri child(Context c,Uri tree,Uri parent,String name) throws Exception {
        Uri children=DocumentsContract.buildChildDocumentsUriUsingTree(tree,DocumentsContract.getDocumentId(parent));
        try(Cursor cur=c.getContentResolver().query(children,new String[]{DocumentsContract.Document.COLUMN_DOCUMENT_ID,DocumentsContract.Document.COLUMN_DISPLAY_NAME,DocumentsContract.Document.COLUMN_MIME_TYPE},null,null,null)){
            if(cur!=null)while(cur.moveToNext())if(name.equals(cur.getString(1))){if(!DocumentsContract.Document.MIME_TYPE_DIR.equals(cur.getString(2)))throw new IOException("Dossier occupé par un fichier : "+name);return DocumentsContract.buildDocumentUriUsingTree(tree,cur.getString(0));}}
        Uri made=DocumentsContract.createDocument(c.getContentResolver(),parent,DocumentsContract.Document.MIME_TYPE_DIR,name);if(made==null)throw new IOException("Dossier refusé : "+name);return made;
    }
    private static VideoDestination tree(Context c,Uri tree,String name,boolean camera) throws Exception {
        Uri parent=DocumentsContract.buildDocumentUriUsingTree(tree,DocumentsContract.getTreeDocumentId(tree));
        if(camera){String[] p=DocumentsContract.getTreeDocumentId(tree).split(":",2);String path=p.length>1?p[1]:"";if(path.isEmpty())parent=child(c,tree,parent,"DCIM");if(!path.equals("DCIM/Camera"))parent=child(c,tree,parent,"Camera");}
        VideoDestination out=new VideoDestination();out.uri=DocumentsContract.createDocument(c.getContentResolver(),parent,"video/mp4",name);
        if(out.uri==null)throw new IOException("Création vidéo refusée");
        try{out.fd=c.getContentResolver().openFileDescriptor(out.uri,"rw");if(out.fd==null)throw new IOException("Ouverture vidéo refusée");out.label=Uri.decode(DocumentsContract.getDocumentId(out.uri));return out;}catch(Exception e){DocumentsContract.deleteDocument(c.getContentResolver(),out.uri);throw e;}
    }
    private static void space(File dir,long reserve) throws IOException {if(dir!=null&&dir.getUsableSpace()<reserve)throw new IOException("Espace vidéo insuffisant");}
    public static VideoDestination open(Context c,String custom,String name,long reserve) throws Exception {
        if(!custom.isEmpty())try{
            Uri tree=Uri.parse(custom);String volume=DocumentsContract.getTreeDocumentId(tree).split(":",2)[0];
            for(File dir:c.getExternalFilesDirs(null))if(dir!=null&&(volume.equals("primary")?Environment.isExternalStorageEmulated(dir):dir.getAbsolutePath().contains("/"+volume+"/")))space(dir,reserve);
            return tree(c,tree,name,false);
        }catch(Exception e){ErrorsR8.log(c,"Dossier choisi indisponible : "+e);}
        StorageManager sm=(StorageManager)c.getSystemService(Context.STORAGE_SERVICE);
        List<StorageVolume> volumes=new ArrayList<>();for(StorageVolume v:sm.getStorageVolumes())if(v.isRemovable()&&mounted(v))volumes.add(v);for(StorageVolume v:sm.getStorageVolumes())if(v.isPrimary()&&mounted(v))volumes.add(v);
        for(StorageVolume v:volumes)try{
            File probe=null;for(File dir:c.getExternalFilesDirs(null))if(dir!=null){StorageVolume sv=sm.getStorageVolume(dir);if(sv!=null&&sv.equals(v)){probe=dir;break;}}space(probe,reserve);
            if(Build.VERSION.SDK_INT>=29){
                String volume=v.isPrimary()?MediaStore.VOLUME_EXTERNAL_PRIMARY:v.getUuid().toLowerCase(Locale.ROOT);
                if(!MediaStore.getExternalVolumeNames(c).contains(volume))continue;
                ContentValues values=new ContentValues();values.put(MediaStore.Video.Media.DISPLAY_NAME,name);values.put(MediaStore.Video.Media.MIME_TYPE,"video/mp4");values.put(MediaStore.Video.Media.RELATIVE_PATH,"DCIM/Camera");values.put(MediaStore.Video.Media.IS_PENDING,1);
                VideoDestination out=new VideoDestination();out.uri=c.getContentResolver().insert(MediaStore.Video.Media.getContentUri(volume),values);if(out.uri==null)throw new IOException("MediaStore refusé");
                try{out.fd=c.getContentResolver().openFileDescriptor(out.uri,"rw");if(out.fd==null)throw new IOException("MediaStore ouverture refusée");out.pending=true;out.label=(v.isPrimary()?"Téléphone":"SD")+" / DCIM/Camera/"+name;return out;}catch(Exception e){c.getContentResolver().delete(out.uri,null,null);throw e;}
            }
            Uri grant=grantedTree(c,v.isPrimary()?"primary":v.getUuid());if(grant!=null)return tree(c,grant,name,true);
            if(v.isPrimary()){
                File directory=new File(Environment.getExternalStoragePublicDirectory(Environment.DIRECTORY_DCIM),"Camera");if(!directory.isDirectory()&&!directory.mkdirs())throw new IOException("DCIM/Camera inaccessible");space(directory,reserve);
                File f=new File(directory,name);if(!f.createNewFile())throw new IOException("Nom vidéo déjà présent");VideoDestination out=new VideoDestination();out.uri=Uri.fromFile(f);out.fd=ParcelFileDescriptor.open(f,ParcelFileDescriptor.MODE_READ_WRITE);out.label=f.getAbsolutePath();return out;
            }
            ErrorsR8.log(c,"SD présente mais accès DCIM non autorisé : repli téléphone/DCIM/Camera");
        }catch(Exception e){ErrorsR8.log(c,"Destination "+v.getDescription(c)+" indisponible : "+e);}
        throw new IOException("DCIM/Camera inaccessible sur SD et téléphone. Autoriser le stockage ou choisir un dossier.");
    }
    public void finish(Context c,boolean keep) throws Exception {
        if(fd!=null){fd.close();fd=null;}
        if(!keep){if("file".equals(uri.getScheme())){if(!new File(uri.getPath()).delete())throw new IOException("Suppression prise vide refusée");}else if(DocumentsContract.isDocumentUri(c,uri))DocumentsContract.deleteDocument(c.getContentResolver(),uri);else c.getContentResolver().delete(uri,null,null);}
        else if(pending){ContentValues v=new ContentValues();v.put(MediaStore.Video.Media.IS_PENDING,0);c.getContentResolver().update(uri,v,null,null);}
        else {
            String path=null;
            if("file".equals(uri.getScheme()))path=uri.getPath();
            else if(DocumentsContract.isDocumentUri(c,uri)&&"com.android.externalstorage.documents".equals(uri.getAuthority())){
                String[] parts=DocumentsContract.getDocumentId(uri).split(":",2);
                if(parts.length==2)path=(parts[0].equals("primary")?Environment.getExternalStorageDirectory().getAbsolutePath():"/storage/"+parts[0])+"/"+parts[1];
            }
            if(path!=null)android.media.MediaScannerConnection.scanFile(c,new String[]{path},new String[]{"video/mp4"},null);
        }
    }
}

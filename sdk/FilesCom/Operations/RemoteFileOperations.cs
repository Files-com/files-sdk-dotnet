using FilesCom.Util;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace FilesCom.Operations
{
    // Imported inside the namespace so that model names, such as Lock, take precedence over those of the namespaces
    // above, such as System.Threading.Lock. A type of this namespace still takes precedence over a model of the same
    // name (a model UserOperations beside the operations class of User), so code here names models in their own
    // namespace (model_type, qualified: true).
    using FilesCom.Models;

    /// <summary>
    /// RemoteFile operations that run with one client: its endpoint, credentials and connections. Get them from
    /// <see cref="FilesClient.RemoteFiles"/>. The objects and lists they return keep using that client.
    /// </summary>
    /// <remarks>
    /// Each method matches the static <see cref="global::FilesCom.Models.RemoteFile"/> method of the same name. Methods that send a request
    /// are named with Async and take a cancellation token. The dictionaries you pass are copied, never changed.
    /// </remarks>
    public sealed class RemoteFileOperations
    {
        private readonly FilesClient client;

        internal RemoteFileOperations(FilesClient client)
        {
            this.client = client;
        }

        /// <summary>
        /// Makes a RemoteFile that belongs to this client, without sending a request. Its methods, such as SaveAsync,
        /// then run with this client.
        /// </summary>
        /// <param name="attributes">The object's attributes, keyed by their API names. Null for none.</param>
        /// <param name="options">Request options, such as api_key, session_id or workspace_id.</param>
        public global::FilesCom.Models.RemoteFile New(Dictionary<string, object> attributes = null, Dictionary<string, object> options = null)
        {
            global::FilesCom.Models.RemoteFile model = new global::FilesCom.Models.RemoteFile(attributes, null);
            ((IModel)model).SetContext(client, options, null);
            return model;
        }

        /// <summary>
        /// Download File
        ///
        /// Parameters:
        ///   action - string - Can be blank, `redirect` or `stat`.  If set to `stat`, we will return file information but without a download URL, and without logging a download.  If set to `redirect` we will serve a 302 redirect directly to the file.  This is used for integrations with Zapier, and is not recommended for most integrations.
        ///   preview_size - string - Request a preview size.  Can be `small` (default), `large`, `xlarge`, or `pdf`.
        ///   with_previews - boolean - Include file preview information?
        ///   with_priority_color - boolean - Include file priority color information?
        ///   with_direct_connection_info - boolean - Include optional direct connection information for a direct Agent transfer attempt?
        /// </summary>
        /// <param name="path">Path to operate on.</param>
        /// <param name="parameters">The operation's parameters listed in the summary, keyed by their API names.</param>
        /// <param name="options">Request options, such as api_key, session_id or workspace_id.</param>
        /// <param name="cancellationToken">Stops the request.</param>
        public Task<global::FilesCom.Models.RemoteFile> DownloadAsync(
            string path,
            Dictionary<string, object> parameters = null,
            Dictionary<string, object> options = null,
            CancellationToken cancellationToken = default
        )
        {
            return global::FilesCom.Models.RemoteFile.DownloadCore(new OperationContext(client), path, DictionaryUtil.Copy(parameters), DictionaryUtil.Copy(options), cancellationToken);
        }

        /// <summary>
        /// Parameters:
        ///   path (required) - string - Path to operate on.
        ///   action - string - The action to perform.  Can be `append`, `attachment`, `end`, `upload`, `put`, or may not exist
        ///   custom_metadata - object - Custom metadata map to save when `action=end` completes the upload.  Replaces existing metadata; an empty map clears it.  No separate metadata-edit permission is required.  Supported on native files and configured remote mounts, excluding remote server automount paths.  Limited to 32 keys, 256 characters per key and 1024 characters per value.
        ///   etags[etag] (required) - array(string) - etag identifier.
        ///   etags[part] (required) - array(int64) - Part number.
        ///   length - int64 - Length of file.
        ///   mkdir_parents - boolean - Create parent directories if they do not exist?
        ///   part - int64 - Part if uploading a part.
        ///   parts - int64 - How many parts to fetch?
        ///   provided_mtime - string - User provided modification time.
        ///   ref - string -
        ///   restart - int64 - File byte offset to restart from.
        ///   size - int64 - Size of file.
        ///   copy_behaviors - boolean - If copying a folder, also copy supported behaviors, email notification subscriptions, and per-folder branding to the destination folder tree?
        ///   structure - string - If copying folder, copy just the structure?
        ///   with_rename - boolean - Allow file rename instead of overwrite?
        ///   buffered_upload - boolean - If true, and the path refers to a destination not stored on Files.com (such as a remote server mount), the upload will be uploaded first to Files.com before being sent to the remote server mount. This can allow clients to upload using parallel parts to a remote server destination that does not offer parallel parts support natively.
        ///   with_direct_connection_info - boolean - Include optional direct connection information for a direct Agent transfer attempt?
        /// </summary>
        /// <param name="path">Path to operate on.</param>
        /// <param name="parameters">The operation's parameters listed in the summary, keyed by their API names.</param>
        /// <param name="options">Request options, such as api_key, session_id or workspace_id.</param>
        /// <param name="cancellationToken">Stops the request.</param>
        public Task<global::FilesCom.Models.RemoteFile> CreateAsync(
            string path,
            Dictionary<string, object> parameters = null,
            Dictionary<string, object> options = null,
            CancellationToken cancellationToken = default
        )
        {
            return global::FilesCom.Models.RemoteFile.CreateCore(new OperationContext(client), path, DictionaryUtil.Copy(parameters), DictionaryUtil.Copy(options), cancellationToken);
        }

        /// <summary>
        /// Parameters:
        ///   custom_metadata - object - Custom metadata map. Replaces existing metadata; an empty map clears it. Requires Full or Admin permission. Uploaders with Write permission can supply custom metadata when completing an upload instead.
        ///   provided_mtime - string - Modified time of file.
        ///   priority_color - string - Priority/Bookmark color of file.
        /// </summary>
        /// <param name="path">Path to operate on.</param>
        /// <param name="parameters">The operation's parameters listed in the summary, keyed by their API names.</param>
        /// <param name="options">Request options, such as api_key, session_id or workspace_id.</param>
        /// <param name="cancellationToken">Stops the request.</param>
        public Task<global::FilesCom.Models.RemoteFile> UpdateAsync(
            string path,
            Dictionary<string, object> parameters = null,
            Dictionary<string, object> options = null,
            CancellationToken cancellationToken = default
        )
        {
            return global::FilesCom.Models.RemoteFile.UpdateCore(new OperationContext(client), path, DictionaryUtil.Copy(parameters), DictionaryUtil.Copy(options), cancellationToken);
        }

        /// <summary>
        /// Parameters:
        ///   recursive - boolean - If true, will recursively delete folders.  Otherwise, will error on non-empty folders.
        /// </summary>
        /// <param name="path">Path to operate on.</param>
        /// <param name="parameters">The operation's parameters listed in the summary, keyed by their API names.</param>
        /// <param name="options">Request options, such as api_key, session_id or workspace_id.</param>
        /// <param name="cancellationToken">Stops the request.</param>
        public Task DeleteAsync(
            string path,
            Dictionary<string, object> parameters = null,
            Dictionary<string, object> options = null,
            CancellationToken cancellationToken = default
        )
        {
            return global::FilesCom.Models.RemoteFile.DeleteCore(new OperationContext(client), path, DictionaryUtil.Copy(parameters), DictionaryUtil.Copy(options), cancellationToken);
        }

        /// <summary>
        /// Parameters:
        ///   recursive - boolean - If true, will recursively delete folders.  Otherwise, will error on non-empty folders.
        /// </summary>
        /// <param name="path">Path to operate on.</param>
        /// <param name="parameters">The operation's parameters listed in the summary, keyed by their API names.</param>
        /// <param name="options">Request options, such as api_key, session_id or workspace_id.</param>
        /// <param name="cancellationToken">Stops the request.</param>
        public Task DestroyAsync(
            string path,
            Dictionary<string, object> parameters = null,
            Dictionary<string, object> options = null,
            CancellationToken cancellationToken = default
        )
        {
            return global::FilesCom.Models.RemoteFile.DeleteCore(new OperationContext(client), path, DictionaryUtil.Copy(parameters), DictionaryUtil.Copy(options), cancellationToken);
        }

        /// <summary>
        /// List the contents of a ZIP file
        /// </summary>
        /// <param name="path">Path to operate on.</param>
        /// <param name="parameters">The operation takes no parameters besides path.</param>
        /// <param name="options">Request options, such as api_key, session_id or workspace_id.</param>
        /// <param name="cancellationToken">Stops the request.</param>
        public Task<global::FilesCom.Models.ZipListEntry[]> ZipListContentsAsync(
            string path,
            Dictionary<string, object> parameters = null,
            Dictionary<string, object> options = null,
            CancellationToken cancellationToken = default
        )
        {
            return global::FilesCom.Models.RemoteFile.ZipListContentsCore(new OperationContext(client), path, DictionaryUtil.Copy(parameters), DictionaryUtil.Copy(options), cancellationToken);
        }

        /// <summary>
        /// Parameters:
        ///   path (required) - string - Path to operate on.
        ///   preview_size - string - Request a preview size.  Can be `small` (default), `large`, `xlarge`, or `pdf`.
        ///   with_previews - boolean - Include file preview information?
        ///   with_priority_color - boolean - Include file priority color information?
        /// </summary>
        /// <param name="path">Path to operate on.</param>
        /// <param name="parameters">The operation's parameters listed in the summary, keyed by their API names.</param>
        /// <param name="options">Request options, such as api_key, session_id or workspace_id.</param>
        /// <param name="cancellationToken">Stops the request.</param>
        public Task<global::FilesCom.Models.RemoteFile> FindAsync(
            string path,
            Dictionary<string, object> parameters = null,
            Dictionary<string, object> options = null,
            CancellationToken cancellationToken = default
        )
        {
            return global::FilesCom.Models.RemoteFile.FindCore(new OperationContext(client), path, DictionaryUtil.Copy(parameters), DictionaryUtil.Copy(options), cancellationToken);
        }

        /// <summary>
        /// Parameters:
        ///   path (required) - string - Path to operate on.
        ///   preview_size - string - Request a preview size.  Can be `small` (default), `large`, `xlarge`, or `pdf`.
        ///   with_previews - boolean - Include file preview information?
        ///   with_priority_color - boolean - Include file priority color information?
        /// </summary>
        /// <param name="path">Path to operate on.</param>
        /// <param name="parameters">The operation's parameters listed in the summary, keyed by their API names.</param>
        /// <param name="options">Request options, such as api_key, session_id or workspace_id.</param>
        /// <param name="cancellationToken">Stops the request.</param>
        public Task<global::FilesCom.Models.RemoteFile> GetAsync(
            string path,
            Dictionary<string, object> parameters = null,
            Dictionary<string, object> options = null,
            CancellationToken cancellationToken = default
        )
        {
            return global::FilesCom.Models.RemoteFile.FindCore(new OperationContext(client), path, DictionaryUtil.Copy(parameters), DictionaryUtil.Copy(options), cancellationToken);
        }

        /// <summary>
        /// Parameters:
        ///   paths (required) - array(string) - Paths to include in the ZIP.
        ///   destination (required) - string - Destination file path for the ZIP.
        ///   archive_format - string - Archive format to create.
        ///   overwrite - boolean - Overwrite existing file in the destination?
        /// </summary>
        /// <param name="parameters">The operation's parameters listed in the summary, keyed by their API names.</param>
        /// <param name="options">Request options, such as api_key, session_id or workspace_id.</param>
        /// <param name="cancellationToken">Stops the request.</param>
        public Task<global::FilesCom.Models.FileAction> ZipAsync(

            Dictionary<string, object> parameters = null,
            Dictionary<string, object> options = null,
            CancellationToken cancellationToken = default
        )
        {
            return global::FilesCom.Models.RemoteFile.ZipCore(new OperationContext(client), DictionaryUtil.Copy(parameters), DictionaryUtil.Copy(options), cancellationToken);
        }

        /// <summary>
        /// Extract a ZIP file to a destination folder
        ///
        /// Parameters:
        ///   destination (required) - string - Destination folder path for extracted files.
        ///   filename - string - Optional single entry filename to extract.
        ///   overwrite - boolean - Overwrite existing files in the destination?
        /// </summary>
        /// <param name="path">ZIP file path to extract.</param>
        /// <param name="parameters">The operation's parameters listed in the summary, keyed by their API names.</param>
        /// <param name="options">Request options, such as api_key, session_id or workspace_id.</param>
        /// <param name="cancellationToken">Stops the request.</param>
        public Task<global::FilesCom.Models.FileAction> UnzipAsync(
            string path,
            Dictionary<string, object> parameters = null,
            Dictionary<string, object> options = null,
            CancellationToken cancellationToken = default
        )
        {
            return global::FilesCom.Models.RemoteFile.UnzipCore(new OperationContext(client), path, DictionaryUtil.Copy(parameters), DictionaryUtil.Copy(options), cancellationToken);
        }

        /// <summary>
        /// Encrypt a file with GPG and save it to a destination path
        ///
        /// Parameters:
        ///   destination (required) - string - Destination file path for the encrypted file.
        ///   gpg_key_ids - array(int64) - GPG Key IDs to encrypt with.
        ///   gpg_key_partner_id - int64 - Partner ID whose GPG keys should be used for encryption.
        ///   signing_key_id - int64 - Optional GPG Key ID to sign with.
        ///   armor - boolean - Output ASCII-armored encrypted data.
        ///   overwrite - boolean - Overwrite existing file in the destination?
        /// </summary>
        /// <param name="path">Path to operate on.</param>
        /// <param name="parameters">The operation's parameters listed in the summary, keyed by their API names.</param>
        /// <param name="options">Request options, such as api_key, session_id or workspace_id.</param>
        /// <param name="cancellationToken">Stops the request.</param>
        public Task<global::FilesCom.Models.FileAction> GpgEncryptAsync(
            string path,
            Dictionary<string, object> parameters = null,
            Dictionary<string, object> options = null,
            CancellationToken cancellationToken = default
        )
        {
            return global::FilesCom.Models.RemoteFile.GpgEncryptCore(new OperationContext(client), path, DictionaryUtil.Copy(parameters), DictionaryUtil.Copy(options), cancellationToken);
        }

        /// <summary>
        /// Decrypt a GPG-encrypted file and save it to a destination path
        ///
        /// Parameters:
        ///   destination (required) - string - Destination file path for the decrypted file.
        ///   gpg_key_ids - array(int64) - GPG Key IDs to decrypt with. If omitted, every accessible private GPG key in the source workspace is used.
        ///   gpg_key_partner_id - int64 - Partner ID whose GPG keys should be used for decryption.
        ///   use_all_private_keys - boolean - Use every accessible private GPG key in the source workspace for decryption.
        ///   ignore_mdc_error - boolean - Ignore errors from the MDC (modification detection code) check.
        ///   overwrite - boolean - Overwrite existing file in the destination?
        /// </summary>
        /// <param name="path">Path to operate on.</param>
        /// <param name="parameters">The operation's parameters listed in the summary, keyed by their API names.</param>
        /// <param name="options">Request options, such as api_key, session_id or workspace_id.</param>
        /// <param name="cancellationToken">Stops the request.</param>
        public Task<global::FilesCom.Models.FileAction> GpgDecryptAsync(
            string path,
            Dictionary<string, object> parameters = null,
            Dictionary<string, object> options = null,
            CancellationToken cancellationToken = default
        )
        {
            return global::FilesCom.Models.RemoteFile.GpgDecryptCore(new OperationContext(client), path, DictionaryUtil.Copy(parameters), DictionaryUtil.Copy(options), cancellationToken);
        }

        /// <summary>
        /// Transform a file and save the output to a destination path
        ///
        /// Parameters:
        ///   destination (required) - string - Destination file path for the transformed output.
        ///   transform_type (required) - string - Transform type. Supported values are `image_convert`, `document_convert`, and `files_transform_script_execute`.
        ///   target_format (required) - string - Destination format to create.
        ///   script - string - Files TransformScript source. Required when transform_type is `files_transform_script_execute`.
        ///   width - int64 - Maximum output width for image_convert.
        ///   height - int64 - Maximum output height for image_convert.
        ///   overwrite - boolean - Overwrite existing file in the destination?
        /// </summary>
        /// <param name="path">Path to operate on.</param>
        /// <param name="parameters">The operation's parameters listed in the summary, keyed by their API names.</param>
        /// <param name="options">Request options, such as api_key, session_id or workspace_id.</param>
        /// <param name="cancellationToken">Stops the request.</param>
        public Task<global::FilesCom.Models.FileAction> TransformAsync(
            string path,
            Dictionary<string, object> parameters = null,
            Dictionary<string, object> options = null,
            CancellationToken cancellationToken = default
        )
        {
            return global::FilesCom.Models.RemoteFile.TransformCore(new OperationContext(client), path, DictionaryUtil.Copy(parameters), DictionaryUtil.Copy(options), cancellationToken);
        }

        /// <summary>
        /// Move File/Folder
        ///
        /// Parameters:
        ///   destination (required) - string - Move destination path.
        ///   overwrite - boolean - Overwrite existing file(s) in the destination?
        /// </summary>
        /// <param name="path">Path to operate on.</param>
        /// <param name="parameters">The operation's parameters listed in the summary, keyed by their API names.</param>
        /// <param name="options">Request options, such as api_key, session_id or workspace_id.</param>
        /// <param name="cancellationToken">Stops the request.</param>
        public Task<global::FilesCom.Models.FileAction> MoveAsync(
            string path,
            Dictionary<string, object> parameters = null,
            Dictionary<string, object> options = null,
            CancellationToken cancellationToken = default
        )
        {
            return global::FilesCom.Models.RemoteFile.MoveCore(new OperationContext(client), path, DictionaryUtil.Copy(parameters), DictionaryUtil.Copy(options), cancellationToken);
        }

        /// <summary>
        /// Copy File/Folder
        ///
        /// Parameters:
        ///   destination (required) - string - Copy destination path.
        ///   copy_behaviors - boolean - If copying a folder, also copy supported behaviors, email notification subscriptions, and per-folder branding to the destination folder tree?
        ///   structure - boolean - Copy structure only?
        ///   overwrite - boolean - Overwrite existing file(s) in the destination?
        /// </summary>
        /// <param name="path">Path to operate on.</param>
        /// <param name="parameters">The operation's parameters listed in the summary, keyed by their API names.</param>
        /// <param name="options">Request options, such as api_key, session_id or workspace_id.</param>
        /// <param name="cancellationToken">Stops the request.</param>
        public Task<global::FilesCom.Models.FileAction> CopyAsync(
            string path,
            Dictionary<string, object> parameters = null,
            Dictionary<string, object> options = null,
            CancellationToken cancellationToken = default
        )
        {
            return global::FilesCom.Models.RemoteFile.CopyCore(new OperationContext(client), path, DictionaryUtil.Copy(parameters), DictionaryUtil.Copy(options), cancellationToken);
        }

        /// <summary>
        /// Delete File/Folder and return its File Action.  A pending or processing deletion continues in the background after this returns; check its File Migration for completion.  Waiting for the File Migration does not cancel the deletion
        ///
        /// Parameters:
        ///   recursive - boolean - If true, will recursively delete folders.  Otherwise, will error on non-empty folders.
        /// </summary>
        /// <param name="path">Path to operate on.</param>
        /// <param name="parameters">The operation's parameters listed in the summary, keyed by their API names.</param>
        /// <param name="options">Request options, such as api_key, session_id or workspace_id.</param>
        /// <param name="cancellationToken">Stops the request.</param>
        public Task<global::FilesCom.Models.FileAction> BeginDeleteAsync(
            string path,
            Dictionary<string, object> parameters = null,
            Dictionary<string, object> options = null,
            CancellationToken cancellationToken = default
        )
        {
            return global::FilesCom.Models.RemoteFile.BeginDeleteCore(new OperationContext(client), path, DictionaryUtil.Copy(parameters), DictionaryUtil.Copy(options), cancellationToken);
        }

        /// <summary>
        /// Begin File Upload
        ///
        /// Parameters:
        ///   mkdir_parents - boolean - Create parent directories if they do not exist?
        ///   part - int64 - Part if uploading a part.
        ///   parts - int64 - How many parts to fetch?
        ///   ref - string -
        ///   restart - int64 - File byte offset to restart from.
        ///   size - int64 - Total bytes of file being uploaded (include bytes being retained if appending/restarting).
        ///   with_rename - boolean - Allow file rename instead of overwrite?
        ///   buffered_upload - boolean - If true, and the path refers to a destination not stored on Files.com (such as a remote server mount), the upload will be uploaded first to Files.com before being sent to the remote server mount. This can allow clients to upload using parallel parts to a remote server destination that does not offer parallel parts support natively.
        ///   with_direct_connection_info - boolean - Include optional direct connection information for a direct Agent transfer attempt?
        /// </summary>
        /// <param name="path">Path to operate on.</param>
        /// <param name="parameters">The operation's parameters listed in the summary, keyed by their API names.</param>
        /// <param name="options">Request options, such as api_key, session_id or workspace_id.</param>
        /// <param name="cancellationToken">Stops the request.</param>
        public Task<global::FilesCom.Models.FileUploadPart[]> BeginUploadAsync(
            string path,
            Dictionary<string, object> parameters = null,
            Dictionary<string, object> options = null,
            CancellationToken cancellationToken = default
        )
        {
            return global::FilesCom.Models.RemoteFile.BeginUploadCore(new OperationContext(client), path, DictionaryUtil.Copy(parameters), DictionaryUtil.Copy(options), cancellationToken);
        }

        /// <summary>
        /// Waits until Files.com has nothing at <paramref name="path"/>, checking every <paramref name="pollInterval"/>:
        /// for example after deleting a folder with its contents, which Files.com may finish after it answers.
        /// </summary>
        /// <param name="path">The remote path.</param>
        /// <param name="pollInterval">How long to wait between checks; one second if null.</param>
        /// <param name="options">Request options, such as api_key, session_id or workspace_id.</param>
        /// <param name="cancellationToken">
        /// Stops waiting. To limit the wait, use a token that cancels itself, for example from
        /// <see cref="CancellationTokenSource(TimeSpan)"/>.
        /// </param>
        /// <remarks>
        /// Each check asks for the path's details (<see cref="FindAsync"/>), and the wait ends when Files.com answers
        /// that nothing is there (<see cref="NotFoundException"/>). Other errors end the wait with that error.
        /// </remarks>
        /// <exception cref="MissingParameterException"><paramref name="path"/> is null.</exception>
        /// <exception cref="InvalidParameterException"><paramref name="pollInterval"/> is not positive, or more than <see cref="int.MaxValue"/> milliseconds.</exception>
        /// <exception cref="ObjectDisposedException">The client has been disposed.</exception>
        public async Task WaitUntilGoneAsync(string path, TimeSpan? pollInterval = null, Dictionary<string, object> options = null, CancellationToken cancellationToken = default)
        {
            if (path == null)
            {
                throw MissingParameterException.For(nameof(path));
            }
            TimeSpan interval = pollInterval ?? TimeSpan.FromSeconds(1);
            if (interval <= TimeSpan.Zero || interval.TotalMilliseconds > int.MaxValue)
            {
                throw InvalidParameterException.OutOfRange(nameof(pollInterval), interval, "The time between checks must be positive, and at most Int32.MaxValue milliseconds");
            }
            // One operation: every check has the client settings and the request options it started with.
            Dictionary<string, object> requestOptions = DictionaryUtil.Copy(options);
            var context = new OperationContext(client);
            using (OperationContext.OperationScope wait = context.Begin(cancellationToken))
            {
                await RemoteFile.WaitUntilGoneCore(context, path, interval, requestOptions, wait.Token);
            }
        }

        /// <summary>
        /// Downloads the file at <paramref name="path"/> to <paramref name="localPath"/>, creating or replacing it.
        /// </summary>
        /// <param name="path">The remote path of the file.</param>
        /// <param name="localPath">The local file to write. If null, a file with the remote file's name in the current directory.</param>
        /// <param name="options">Request options, such as api_key, session_id or workspace_id.</param>
        /// <param name="cancellationToken">Stops the download.</param>
        /// <returns>The downloaded file's details.</returns>
        /// <remarks>
        /// The local file is closed when the task ends, whether the download succeeds, fails or is cancelled. After a
        /// failure or cancellation it may be left partly written.
        /// </remarks>
        /// <exception cref="InvalidParameterException">On Windows, <paramref name="localPath"/> ends in a device name, such as NUL or CON. Nothing was sent or opened.</exception>
        public Task<RemoteFile> DownloadFileAsync(string path, string localPath = null, Dictionary<string, object> options = null, CancellationToken cancellationToken = default)
        {
            return RemoteFile.DownloadFileCore(client, path, localPath, DictionaryUtil.Copy(options), cancellationToken);
        }

        /// <summary>
        /// Downloads the file at <paramref name="path"/> into <paramref name="stream"/>, from the stream's current position.
        /// </summary>
        /// <param name="path">The remote path of the file.</param>
        /// <param name="stream">The stream to write to. It is borrowed: it is left open, including when the download fails or is cancelled.</param>
        /// <param name="options">Request options, such as api_key, session_id or workspace_id.</param>
        /// <param name="cancellationToken">Stops the download.</param>
        /// <returns>The downloaded file's details.</returns>
        public Task<RemoteFile> DownloadFileAsync(string path, System.IO.Stream stream, Dictionary<string, object> options = null, CancellationToken cancellationToken = default)
        {
            return RemoteFile.DownloadFileCore(client, path, stream, DictionaryUtil.Copy(options), cancellationToken);
        }

        /// <summary>
        /// Uploads the local file at <paramref name="localPath"/> to <paramref name="destinationPath"/>.
        /// </summary>
        /// <param name="localPath">The local file to upload. It is opened, and closed when the task ends.</param>
        /// <param name="destinationPath">The remote path to upload to. If null, the local file's name.</param>
        /// <param name="options">Request options, such as api_key, session_id or workspace_id.</param>
        /// <param name="parameters">Upload parameters, such as mkdir_parents.</param>
        /// <param name="cancellationToken">Stops the upload before its next request. If the final request has been sent, the upload may still complete.</param>
        /// <remarks>
        /// Sends one part at a time. To send parts in parallel, with progress and limits shared between uploads, use
        /// <see cref="FilesClient.Transfers"/> instead.
        /// </remarks>
        public Task<bool> UploadFileAsync(string localPath, string destinationPath = null, Dictionary<string, object> options = null, Dictionary<string, object> parameters = null, CancellationToken cancellationToken = default)
        {
            return RemoteFile.UploadFileCore(new OperationContext(client), localPath, destinationPath, DictionaryUtil.Copy(options), DictionaryUtil.Copy(parameters), cancellationToken);
        }

        /// <summary>
        /// Uploads <paramref name="fileLength"/> bytes from <paramref name="readStream"/> to <paramref name="destinationPath"/>.
        /// </summary>
        /// <param name="destinationPath">The remote path to upload to.</param>
        /// <param name="readStream">
        /// The stream to read from its current position. The upload takes ownership of it and disposes it when the task
        /// ends, whether the upload succeeds, fails or is cancelled.
        /// </param>
        /// <param name="fileLength">The number of bytes to upload. If the stream ends sooner, the upload fails with <see cref="System.IO.EndOfStreamException"/> and is not completed.</param>
        /// <param name="mTime">The file's modification time.</param>
        /// <param name="options">Request options, such as api_key, session_id or workspace_id.</param>
        /// <param name="parameters">Upload parameters, such as mkdir_parents.</param>
        /// <param name="cancellationToken">Stops the upload before its next request. If the final request has been sent, the upload may still complete.</param>
        /// <remarks>
        /// Sends one part at a time. <see cref="FilesClient.Transfers"/> sends parts in parallel, and leaves the stream
        /// it reads open.
        /// </remarks>
        public Task<bool> UploadFileAsync(string destinationPath, System.IO.Stream readStream, Int64 fileLength, DateTime mTime, Dictionary<string, object> options = null, Dictionary<string, object> parameters = null, CancellationToken cancellationToken = default)
        {
            return RemoteFile.UploadFileCore(new OperationContext(client), destinationPath, readStream, fileLength, mTime, DictionaryUtil.Copy(options), DictionaryUtil.Copy(parameters), cancellationToken);
        }

        /// <summary>
        /// Uploads the local file at <paramref name="localPath"/> to the Remote Server with ID <paramref name="remoteServerId"/>,
        /// as <see cref="UploadFileAsync(string, string, Dictionary{string, object}, Dictionary{string, object}, CancellationToken)"/> does.
        /// </summary>
        /// <param name="localPath">The local file to upload. It is opened, and closed when the task ends.</param>
        /// <param name="remoteServerId">The ID of the Remote Server.</param>
        /// <param name="destinationPath">The path to upload to, within the Remote Server. If null, the local file's name.</param>
        /// <param name="options">Request options, such as api_key, session_id or workspace_id.</param>
        /// <param name="parameters">Upload parameters, such as mkdir_parents.</param>
        /// <param name="cancellationToken">Stops the upload before its next request. If the final request has been sent, the upload may still complete.</param>
        public Task<bool> UploadToRemoteServerAsync(string localPath, long remoteServerId, string destinationPath = null, Dictionary<string, object> options = null, Dictionary<string, object> parameters = null, CancellationToken cancellationToken = default)
        {
            return UploadFileAsync(localPath, RemoteFile.UnderscoreUploadDestinationPath("RemoteServers", remoteServerId, localPath, destinationPath), options, parameters, cancellationToken);
        }

        /// <summary>
        /// Uploads <paramref name="fileLength"/> bytes from <paramref name="readStream"/> to the Remote Server with ID <paramref name="remoteServerId"/>,
        /// as <see cref="UploadFileAsync(string, System.IO.Stream, long, DateTime, Dictionary{string, object}, Dictionary{string, object}, CancellationToken)"/> does.
        /// </summary>
        /// <param name="remoteServerId">The ID of the Remote Server.</param>
        /// <param name="destinationPath">The path to upload to, within the Remote Server.</param>
        /// <param name="readStream">
        /// The stream to read from its current position. The upload takes ownership of it and disposes it when the task
        /// ends, whether the upload succeeds, fails or is cancelled.
        /// </param>
        /// <param name="fileLength">The number of bytes to upload. If the stream ends sooner, the upload fails with <see cref="System.IO.EndOfStreamException"/> and is not completed.</param>
        /// <param name="mTime">The file's modification time.</param>
        /// <param name="options">Request options, such as api_key, session_id or workspace_id.</param>
        /// <param name="parameters">Upload parameters, such as mkdir_parents.</param>
        /// <param name="cancellationToken">Stops the upload before its next request. If the final request has been sent, the upload may still complete.</param>
        public Task<bool> UploadToRemoteServerAsync(long remoteServerId, string destinationPath, System.IO.Stream readStream, Int64 fileLength, DateTime mTime, Dictionary<string, object> options = null, Dictionary<string, object> parameters = null, CancellationToken cancellationToken = default)
        {
            return UploadFileAsync(RemoteFile.UnderscoreDestinationPath("RemoteServers", remoteServerId, destinationPath), readStream, fileLength, mTime, options, parameters, cancellationToken);
        }

        /// <summary>
        /// Copies the file or folder at <paramref name="path"/> to the Remote Server with ID <paramref name="remoteServerId"/>.
        /// </summary>
        /// <param name="path">The remote path of the file or folder.</param>
        /// <param name="remoteServerId">The ID of the Remote Server.</param>
        /// <param name="destinationPath">The path to copy to, within the Remote Server.</param>
        /// <param name="parameters">Copy parameters, such as overwrite. The destination is the one <paramref name="destinationPath"/> gives.</param>
        /// <param name="options">Request options, such as api_key, session_id or workspace_id.</param>
        /// <param name="cancellationToken">Stops the request.</param>
        public Task<FileAction> CopyToRemoteServerAsync(string path, long remoteServerId, string destinationPath, Dictionary<string, object> parameters = null, Dictionary<string, object> options = null, CancellationToken cancellationToken = default)
        {
            parameters = parameters != null ? new Dictionary<string, object>(parameters) : new Dictionary<string, object>();
            parameters["destination"] = RemoteFile.UnderscoreDestinationPath("RemoteServers", remoteServerId, destinationPath);
            return CopyAsync(path, parameters, options, cancellationToken);
        }

        /// <summary>
        /// Moves the file or folder at <paramref name="path"/> to the Remote Server with ID <paramref name="remoteServerId"/>.
        /// </summary>
        /// <param name="path">The remote path of the file or folder.</param>
        /// <param name="remoteServerId">The ID of the Remote Server.</param>
        /// <param name="destinationPath">The path to move to, within the Remote Server.</param>
        /// <param name="parameters">Move parameters, such as overwrite. The destination is the one <paramref name="destinationPath"/> gives.</param>
        /// <param name="options">Request options, such as api_key, session_id or workspace_id.</param>
        /// <param name="cancellationToken">Stops the request.</param>
        public Task<FileAction> MoveToRemoteServerAsync(string path, long remoteServerId, string destinationPath, Dictionary<string, object> parameters = null, Dictionary<string, object> options = null, CancellationToken cancellationToken = default)
        {
            parameters = parameters != null ? new Dictionary<string, object>(parameters) : new Dictionary<string, object>();
            parameters["destination"] = RemoteFile.UnderscoreDestinationPath("RemoteServers", remoteServerId, destinationPath);
            return MoveAsync(path, parameters, options, cancellationToken);
        }

        /// <summary>
        /// Uploads the local file at <paramref name="localPath"/> to the Snapshot with ID <paramref name="snapshotId"/>,
        /// as <see cref="UploadFileAsync(string, string, Dictionary{string, object}, Dictionary{string, object}, CancellationToken)"/> does.
        /// </summary>
        /// <param name="localPath">The local file to upload. It is opened, and closed when the task ends.</param>
        /// <param name="snapshotId">The ID of the Snapshot.</param>
        /// <param name="destinationPath">The path to upload to, within the Snapshot. If null, the local file's name.</param>
        /// <param name="options">Request options, such as api_key, session_id or workspace_id.</param>
        /// <param name="parameters">Upload parameters, such as mkdir_parents.</param>
        /// <param name="cancellationToken">Stops the upload before its next request. If the final request has been sent, the upload may still complete.</param>
        public Task<bool> UploadToSnapshotAsync(string localPath, long snapshotId, string destinationPath = null, Dictionary<string, object> options = null, Dictionary<string, object> parameters = null, CancellationToken cancellationToken = default)
        {
            return UploadFileAsync(localPath, RemoteFile.UnderscoreUploadDestinationPath("Snapshots", snapshotId, localPath, destinationPath), options, parameters, cancellationToken);
        }

        /// <summary>
        /// Uploads <paramref name="fileLength"/> bytes from <paramref name="readStream"/> to the Snapshot with ID <paramref name="snapshotId"/>,
        /// as <see cref="UploadFileAsync(string, System.IO.Stream, long, DateTime, Dictionary{string, object}, Dictionary{string, object}, CancellationToken)"/> does.
        /// </summary>
        /// <param name="snapshotId">The ID of the Snapshot.</param>
        /// <param name="destinationPath">The path to upload to, within the Snapshot.</param>
        /// <param name="readStream">
        /// The stream to read from its current position. The upload takes ownership of it and disposes it when the task
        /// ends, whether the upload succeeds, fails or is cancelled.
        /// </param>
        /// <param name="fileLength">The number of bytes to upload. If the stream ends sooner, the upload fails with <see cref="System.IO.EndOfStreamException"/> and is not completed.</param>
        /// <param name="mTime">The file's modification time.</param>
        /// <param name="options">Request options, such as api_key, session_id or workspace_id.</param>
        /// <param name="parameters">Upload parameters, such as mkdir_parents.</param>
        /// <param name="cancellationToken">Stops the upload before its next request. If the final request has been sent, the upload may still complete.</param>
        public Task<bool> UploadToSnapshotAsync(long snapshotId, string destinationPath, System.IO.Stream readStream, Int64 fileLength, DateTime mTime, Dictionary<string, object> options = null, Dictionary<string, object> parameters = null, CancellationToken cancellationToken = default)
        {
            return UploadFileAsync(RemoteFile.UnderscoreDestinationPath("Snapshots", snapshotId, destinationPath), readStream, fileLength, mTime, options, parameters, cancellationToken);
        }

        /// <summary>
        /// Copies the file or folder at <paramref name="path"/> to the Snapshot with ID <paramref name="snapshotId"/>.
        /// </summary>
        /// <param name="path">The remote path of the file or folder.</param>
        /// <param name="snapshotId">The ID of the Snapshot.</param>
        /// <param name="destinationPath">The path to copy to, within the Snapshot.</param>
        /// <param name="parameters">Copy parameters, such as overwrite. The destination is the one <paramref name="destinationPath"/> gives.</param>
        /// <param name="options">Request options, such as api_key, session_id or workspace_id.</param>
        /// <param name="cancellationToken">Stops the request.</param>
        public Task<FileAction> CopyToSnapshotAsync(string path, long snapshotId, string destinationPath, Dictionary<string, object> parameters = null, Dictionary<string, object> options = null, CancellationToken cancellationToken = default)
        {
            parameters = parameters != null ? new Dictionary<string, object>(parameters) : new Dictionary<string, object>();
            parameters["destination"] = RemoteFile.UnderscoreDestinationPath("Snapshots", snapshotId, destinationPath);
            return CopyAsync(path, parameters, options, cancellationToken);
        }

        /// <summary>
        /// Moves the file or folder at <paramref name="path"/> to the Snapshot with ID <paramref name="snapshotId"/>.
        /// </summary>
        /// <param name="path">The remote path of the file or folder.</param>
        /// <param name="snapshotId">The ID of the Snapshot.</param>
        /// <param name="destinationPath">The path to move to, within the Snapshot.</param>
        /// <param name="parameters">Move parameters, such as overwrite. The destination is the one <paramref name="destinationPath"/> gives.</param>
        /// <param name="options">Request options, such as api_key, session_id or workspace_id.</param>
        /// <param name="cancellationToken">Stops the request.</param>
        public Task<FileAction> MoveToSnapshotAsync(string path, long snapshotId, string destinationPath, Dictionary<string, object> parameters = null, Dictionary<string, object> options = null, CancellationToken cancellationToken = default)
        {
            parameters = parameters != null ? new Dictionary<string, object>(parameters) : new Dictionary<string, object>();
            parameters["destination"] = RemoteFile.UnderscoreDestinationPath("Snapshots", snapshotId, destinationPath);
            return MoveAsync(path, parameters, options, cancellationToken);
        }

        /// <summary>
        /// Uploads the local file at <paramref name="localPath"/> to the Child Site with ID <paramref name="siteId"/>,
        /// as <see cref="UploadFileAsync(string, string, Dictionary{string, object}, Dictionary{string, object}, CancellationToken)"/> does.
        /// </summary>
        /// <param name="localPath">The local file to upload. It is opened, and closed when the task ends.</param>
        /// <param name="siteId">The ID of the Child Site.</param>
        /// <param name="destinationPath">The path to upload to, within the Child Site. If null, the local file's name.</param>
        /// <param name="options">Request options, such as api_key, session_id or workspace_id.</param>
        /// <param name="parameters">Upload parameters, such as mkdir_parents.</param>
        /// <param name="cancellationToken">Stops the upload before its next request. If the final request has been sent, the upload may still complete.</param>
        public Task<bool> UploadToChildSiteAsync(string localPath, long siteId, string destinationPath = null, Dictionary<string, object> options = null, Dictionary<string, object> parameters = null, CancellationToken cancellationToken = default)
        {
            return UploadFileAsync(localPath, RemoteFile.UnderscoreUploadDestinationPath("Sites", siteId, localPath, destinationPath), options, parameters, cancellationToken);
        }

        /// <summary>
        /// Uploads <paramref name="fileLength"/> bytes from <paramref name="readStream"/> to the Child Site with ID <paramref name="siteId"/>,
        /// as <see cref="UploadFileAsync(string, System.IO.Stream, long, DateTime, Dictionary{string, object}, Dictionary{string, object}, CancellationToken)"/> does.
        /// </summary>
        /// <param name="siteId">The ID of the Child Site.</param>
        /// <param name="destinationPath">The path to upload to, within the Child Site.</param>
        /// <param name="readStream">
        /// The stream to read from its current position. The upload takes ownership of it and disposes it when the task
        /// ends, whether the upload succeeds, fails or is cancelled.
        /// </param>
        /// <param name="fileLength">The number of bytes to upload. If the stream ends sooner, the upload fails with <see cref="System.IO.EndOfStreamException"/> and is not completed.</param>
        /// <param name="mTime">The file's modification time.</param>
        /// <param name="options">Request options, such as api_key, session_id or workspace_id.</param>
        /// <param name="parameters">Upload parameters, such as mkdir_parents.</param>
        /// <param name="cancellationToken">Stops the upload before its next request. If the final request has been sent, the upload may still complete.</param>
        public Task<bool> UploadToChildSiteAsync(long siteId, string destinationPath, System.IO.Stream readStream, Int64 fileLength, DateTime mTime, Dictionary<string, object> options = null, Dictionary<string, object> parameters = null, CancellationToken cancellationToken = default)
        {
            return UploadFileAsync(RemoteFile.UnderscoreDestinationPath("Sites", siteId, destinationPath), readStream, fileLength, mTime, options, parameters, cancellationToken);
        }

        /// <summary>
        /// Copies the file or folder at <paramref name="path"/> to the Child Site with ID <paramref name="siteId"/>.
        /// </summary>
        /// <param name="path">The remote path of the file or folder.</param>
        /// <param name="siteId">The ID of the Child Site.</param>
        /// <param name="destinationPath">The path to copy to, within the Child Site.</param>
        /// <param name="parameters">Copy parameters, such as overwrite. The destination is the one <paramref name="destinationPath"/> gives.</param>
        /// <param name="options">Request options, such as api_key, session_id or workspace_id.</param>
        /// <param name="cancellationToken">Stops the request.</param>
        public Task<FileAction> CopyToChildSiteAsync(string path, long siteId, string destinationPath, Dictionary<string, object> parameters = null, Dictionary<string, object> options = null, CancellationToken cancellationToken = default)
        {
            parameters = parameters != null ? new Dictionary<string, object>(parameters) : new Dictionary<string, object>();
            parameters["destination"] = RemoteFile.UnderscoreDestinationPath("Sites", siteId, destinationPath);
            return CopyAsync(path, parameters, options, cancellationToken);
        }

        /// <summary>
        /// Moves the file or folder at <paramref name="path"/> to the Child Site with ID <paramref name="siteId"/>.
        /// </summary>
        /// <param name="path">The remote path of the file or folder.</param>
        /// <param name="siteId">The ID of the Child Site.</param>
        /// <param name="destinationPath">The path to move to, within the Child Site.</param>
        /// <param name="parameters">Move parameters, such as overwrite. The destination is the one <paramref name="destinationPath"/> gives.</param>
        /// <param name="options">Request options, such as api_key, session_id or workspace_id.</param>
        /// <param name="cancellationToken">Stops the request.</param>
        public Task<FileAction> MoveToChildSiteAsync(string path, long siteId, string destinationPath, Dictionary<string, object> parameters = null, Dictionary<string, object> options = null, CancellationToken cancellationToken = default)
        {
            parameters = parameters != null ? new Dictionary<string, object>(parameters) : new Dictionary<string, object>();
            parameters["destination"] = RemoteFile.UnderscoreDestinationPath("Sites", siteId, destinationPath);
            return MoveAsync(path, parameters, options, cancellationToken);
        }
    }
}
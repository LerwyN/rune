# Neon image storage setup

Images are files, not PostgreSQL rows. The app stores their public URLs in `Games` and `GameImages`, and stores new uploaded files in a Neon Object Storage bucket. Development uses `wwwroot/uploads` locally. Production refuses local-disk uploads so a Render restart cannot silently discard them.

## Create the bucket

In the Neon Console, open the same project and branch used by the app, then create an Object Storage bucket named `rune-assets` with `public_read` access. These are public store images, so anyone who has an image URL can view it.

Create or copy an S3 credential scoped to this bucket/branch. Add these variables to the **Render web service** (never to Git or `appsettings.json`):

| Render variable | Value |
| --- | --- |
| `NeonStorage__Bucket` | `rune-assets` |
| `AWS_ENDPOINT_URL_S3` | Neon branch S3 endpoint |
| `AWS_ACCESS_KEY_ID` | Neon S3 access key |
| `AWS_SECRET_ACCESS_KEY` | Neon S3 secret key |
| `AWS_REGION` | Region shown for the Neon storage endpoint (often `us-east-2`) |

The endpoint and credentials must belong to the same Neon branch as the bucket. Keep the bucket public-read setting in Neon; the app deliberately does not send S3 ACLs.

After saving the variables, deploy the updated app. New cover, banner, and gallery uploads are validated as JPEG, PNG, or WEBP, limited to 10 MB each, and stored under randomized object names. The app then writes the returned object URL to Neon PostgreSQL.

## Existing images

This code change does not recreate files that were only present on Render. The repository currently contains 36 tracked static images under `wwwroot/images`; URLs under `/images/` should resolve after a deploy. Any remaining image URLs that point to an old Render host or a missing upload must be recovered from the old Render service/disk or from a local backup, uploaded to `rune-assets`, and updated in the corresponding database rows. Do not remove the old Render database or disk until that recovery is complete.

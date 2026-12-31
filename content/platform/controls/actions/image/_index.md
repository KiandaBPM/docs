---
title: "Image control"
linkTitle: "Image control"
typora-root-url: ..\..\..\..\..\static
---

An **Image** control displays a picture on a form. Choose a URL for a fixed image shared across records, or a **File** field for a picture that can vary with each record. The File field holds the upload. The Image control displays it and can offer annotation tools.

**Example — compare a diagram with a site photo**

For the same pump diagram on every inspection, use a URL. For a photograph that each inspector can mark up, use the inspection's File field.

## How to get started

![An Image URL displays a shared diagram. For a photo taken on site, collect it in a File field, select that source in Image and enable annotation.](/images/action-guide-photo-source.svg)

*Choose the source before configuring annotations. Only a File field source offers the annotation settings.*

Open a test process you can edit in **Administration** > **Designer** and select the inspection form. For a shared diagram, choose **Controls** > **Actions** > **Image**. Give the field a title, choose **Image URL** for **Image source** and enter the direct address of an image your inspectors can open. Set the maximum height and width in pixels and select **OK**.

For the site photo, use the following two fields instead.

### Collect the photo in a File field

1. Select the panel for the inspection notes. Choose **Controls** > **Input** > [File](/platform/controls/input/file-upload/). Set **Title** to `Site photos`.
2. Under **Save location**, choose a **Destination** for test photos. Start with an isolated folder and a disposable copy of a photo. To store photos in a SharePoint library, see [Store quotes and site photos](/platform/connectors/sharepoint/#store-quotes-and-site-photos).
3. Under **Upload & file handling**, set **Allow uploading multiple files** and **Enable media capture** to **Yes**. Enter `image/*` in **File extension**. Try the camera on the intended device or choose an image from the file picker.
4. For this annotation exercise, set **Allow file override** to **Yes**. Leave **Allow remove file** at **No**. Select **OK**. Keep **Site photos** visible so the inspector has somewhere to add a photo.

![File settings for image uploads with override, multiple files and media capture enabled and removal off.](/images/action-guide-photo.jpg)

*Override lets a user replace a file. Use a test copy. For a collection-only form you can leave override off.*

### Display the photo in an Image field

1. Select the panel containing **Site photos**. Choose **Controls** > **Actions** > **Image**. Set **Title** to `Inspection photo` and check **Name (Unique)**, for example `inspectionPhoto`.
2. Set **Image source** to **File field**. Open the **File field** selector, expand the inspection form and select **Site photos**. This links the two fields. The inspector supplies the photo on the running form.

![Choosing File field as the image source reveals an empty field selector.](/images/action-guide-source.jpg)

*Choose the upload field in this selector. The Image field uses the file from the current record.*

3. Try **360** for **Image max height** and **640** for **Image max width**. These are display limits in pixels.
4. Set **Enable image annotations** to **Yes**. Set **Keep original image** to **Yes** so the reviewer can compare the original photo with the marked copy.
5. Choose **Display images inline** to display images alongside the form content. Keep **Enable quick remove image** at **No** for this exercise. Turning it on gives users a bin on the Image field. Review the [File removal settings](/platform/controls/input/file-upload/#control-replacement-and-removal) before offering removal.
6. Select **OK** and save the design.

![Image height 360, width 640, annotations on, Keep original image and inline display on, quick removal off.](/images/action-guide-keep.jpg)

*If Keep original image is missing, check the source and turn on annotations.*

### Mark the joint for the reviewer

In an isolated test inspection, add one sample picture to **Site photos**. Open the picture in **Inspection photo** and select **Annotate Image**. Draw an arrow towards the joint, add `Check joint` and save the annotation. Then save the inspection so the reviewer can reopen it.

<picture>
  <source media="(prefers-reduced-motion: no-preference)" srcset="/images/action-guide-annotate.gif">
  <img src="/images/action-guide-photo-check.svg" alt="With Keep original image on, compare the unmarked pump photo with the copy showing an arrow and Check joint." style="max-width:100%;height:auto">
</picture>

*Illustrated example. Compare the original with the marked copy.* [Replay the GIF](/images/action-guide-annotate.gif) · [View the still](/images/action-guide-photo-check.svg)

| Tool | When to use it |
| --- | --- |
| ![Arrow](/images/image-annotate-arrow.jpg) Arrow | Point to the exact joint. |
| ![Circle](/images/image-annotate-circle.jpg) Circle or ![Rectangle](/images/image-annotate-rectangle.jpg) Rectangle | Outline the area the reviewer should check. |
| ![Text](/images/image-annotate-text.jpg) Text | Add a short note beside the mark. |
| ![Pen](/images/image-annotate-pen.jpg) Pen | Trace an irregular outline freehand. |
| ![Undo](/images/image-annotate-undo.jpg) Undo or ![Redo](/images/image-annotate-redo.jpg) Redo | Reverse the latest change or restore it. |
| ![Save](/images/image-annotate-save.jpg) Save | Apply the annotation to the image. |

### How to edit, move and delete Image fields

Use the handle and pencil to edit the Image field. Select **OK** and drag the handle to reposition it. To remove the display from the design, check dependencies, select **Inspection photo**, choose the bin and confirm **OK**. Check the field title first so you keep the **Site photos** upload control.

### How to view and edit Image control Field properties

Select **Inspection photo**. In **Field properties**, check **Show title**, **Visible**, **Enabled** and **Layout**. Check the mobile width and whether the arrow is visible without covering the joint. If the image is blank, check the selected File field, its contents on this record and the reader's access to the destination.

### Saving changes and version history

Save in Designer. Use **Design Version History** to revisit the design. Reopen the test inspection and check the original and the annotated copy side by side. Verify both files at the **Destination** chosen on **Site photos**. If the mark is missing, check **Allow file override**, the annotation's **Save** action and the [record's save rule](/platform/rules/form-actions/save-form/).

### What's next  ![Idea icon](/images/18.png)

[Add the inspector's signature](/platform/controls/actions/signature/) below the photo or return to [Actions](/platform/controls/actions/).

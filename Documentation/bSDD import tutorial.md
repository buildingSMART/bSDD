## Publishing the first data dictionary in bSDD

In this tutorial, we explain how to publish and manage bSDD content using [the bSDD Manage portal](https://manage.bsdd.buildingsmart.org/).

<h3 id="register">1. Register/log in with user account in the bSDD Manage</h3>

Go to [the bSDD Manage portal](https://manage.bsdd.buildingsmart.org/). If you do not have a bSDD buildingSMART account yet, choose "Sign up now"; otherwise, choose "Sign in".

<h3 id="register">2. Register your organisation</h3>

Each data dictionary in bSDD is published on behalf of a registered organisation. If this is the first time you are uploading, you need to register your organisation in the bSDD. Go to: https://manage.bsdd.buildingsmart.org/my-organization and use `REGISTER NEW ORGANISATION`.

Initially, newly registered organisations are placed in quarantine. They can create and publish dictionaries, and these dictionaries are visible to the public. However, dictionaries published by organisations in quarantine can only have the status Preview - they cannot be changed to Active. The bSDD team will review newly registered organisations. Once an organisation has been verified, we will enable full publishing functionality. You will be informed by e-mail about the outcome of the review. If we need additional information or have questions about a registration, we will contact the organisation directly. If an organisation does not pass the review, we reserve the right to remove its published content from bSDD.

> __Note:__ The number of organisations a user can register within a week is limited.

> Do you want to only experiment with bSDD without registering your organisation? We can add you to the DEMO organisation. For this and other requests, contact us: [CONTACT FORM](https://share.hsforms.com/1RtgbtGyIQpCd7Cdwt2l67A2wx5h).

<h3 id="prepare">3. Prepare the content</h3>

The primary form of data upload to bSDD is a properly structured JSON file. In [the data model documentation](https://technical.buildingsmart.org/services/bsdd/data-structure/), we specify what such a file should contain and how to structure it.

You can manually create such a file by coping <a href="../Model/Import%20Model/bsdd-import-model.json">the JSON template</a>, or use <a href="../Model/Import%20Model/spreadsheet-import/">the Excel template instructions</a>. Alternatively, use one of <a href="https://technical.buildingsmart.org/resources/software-implementations/?filter_5=bSDD+submit%2Fmanage&amp;mode=any">the third-party tools to manage and upload data dictionaries in bSDD</a>.

#### General guidelines

- Fill in all the required attributes.
- You cannot upload the content in parts. All classes and properties of one dictionary must be in one file.
- Manage and publish translations in a separate file.
- Make specific dictionaries; don't try to put too much data into one dictionary.
- Link new classes to IFC entities for increased usability. This way, the software knows how to represent the class in IFC.
- Add existing properties to your content instead of replicating them.
- When assigning a property to a class, give it a 'property set' name to know how to structure it in a model (avoid using the 'Pset_' prefix. This is restricted to IFC only)
- Naming conventions and guidelines - the dictionary name needs to be unique. Avoid the use of a name that is too generic. Avoid names that conflict with other dictionaries. For example, do not create classes with an 'Ifc' prefix. Avoid replicating content from other dictionaries. Some licenses do not allow redistribution or modifications. It's a good practice to reuse content by linking it to your dictionary. For example, you can add properties from other dictionaries to your class. 
- Dictionary code - the dictionary code needs to be unique in the bSDD; choose one that is recognisable with the dictionary name. The dictionary code is used to generate the URIs of all the resources, so it should be short and preferably without spaces. 

**Read more** about good practices for creating data dictionaries: https://technical.buildingsmart.org/services/bsdd/guidelines/

<h3 id="upload">4. Upload</h3>

Go back to the [the bSDD Manage portal](https://manage.bsdd.buildingsmart.org/). 

> __Note:__ If the bSDD Manage portal shows an error at startup or you keep seeing the spinner icon, try pressing:
> - on Windows / Linux: Ctrl + Shift + R or Ctrl + F5
> - on Mac: Cmd + Shift + R.
>   
> If that doesn't work, then try an "incognito" or "InPrivate" window of your browser and then navigate to the bSDD Manage portal. If that still doesn't work, then contact us: [CONTACT FORM](https://share.hsforms.com/1RtgbtGyIQpCd7Cdwt2l67A2wx5h).

Go to the Dictionaries tab and select your organisation. If you belong to only one organisation, it will appear immediately on the list.

Using the "Select file" button, load your dictionary JSON file. The maximum size of a JSON file is 100 MB. For larger dictionaries, you can upload a zip file (max 50 MB) containing exactly one JSON file (max 200 MB).

<img src="https://raw.githubusercontent.com/buildingSMART/bSDD/refs/heads/master/Documentation/graphics/bSDD%20management%20portal.png" alt="bSDD manage" style="width: 800px" />

The `Validate` button allows to check if the JSON file is compliant with the bSDD data model and can be imported. We recommend using it with every upload.
The `Import` button publishes the preloaded file to the bSDD database.
The `Test dictionary` checkbox is recommended if you are only experimenting with the upload. Test dictionaries cannot be activated and will remain publicly visible for 60 days, after which they will be automatically deleted. The only option to prevent this is to delete and reupload the dictionary.

> __Warning:__ Uploading a new file with the same version number as already existing will replace the content (only if status is `Preview`, as all other content is immutable - [read more below](#the-lifecycle-of-a-dictionary)).

Once the file has been imported, you will receive a more detailed import report by email. It might take up to 15 minutes. If the import routine spots any errors, you will see them listed in the email. Large files (15 MB or more) are validated in the background; the validation results are also sent by email.

> __Warning:__ Uploading will make the content publicly available. Do not publish anything that you don't want to share with the general public, or you don't have sufficient permission. 

> __Note:__ It is possible to restrict the visibility of a dictionary only to certain users. However, this is a paid feature of bSDD. Read more about [Private dictionaries](https://technical.buildingsmart.org/services/bsdd/private-dictionaries/).

<h2 id="dictionary-lifecycle">The lifecycle of a dictionary</h2>

When you publish a new dictionary version in the bSDD, it always initially has the `Preview` status. At this stage, you can **reupload** the content to modify it, **activate** that version, or permanently **delete** it.

<img src="https://raw.githubusercontent.com/buildingSMART/bSDD/refs/heads/master/Documentation/graphics/Content_lifecycle_workflow.jpg" alt="Lifecycle workflow" />

**⚠️ Once the content is activated, it will get an immutable URI, meaning the content will stay in bSDD permanently and can't be deleted.** It is still possible to change the status to `Inactive`, indicating it should no longer be used, but the page will still exist and show the content. Consider that before activating the version of a dictionary.

<h3 id="dictionary-reupload">Publishing a new dictionary version</h3>

Similar to publishing for the first time, you can also upload a new dictionary version by loading a properly structured JSON file and clicking Upload.

<h3 id="dictionary-status">Changing the dictionary status</h3>

As soon as you have at least one version of a dictionary uploaded, you will see a row in the table with the name, version number and other properties of each version. By clicking `action`, you can **download** the JSON file to your computer, **change the status** to `Active`, or **delete** the version (both options are only available if the status is `Preview`).

Logged-in users can also download a dictionary from [the bSDD Search page](https://search.bsdd.buildingsmart.org/), in bSDD JSON format (optionally in one of the available languages) or in SketchUp format. Via the API, use `api/DictionaryDownload/bsdd/v1` (with the optional `LanguageCode` option).

If this option is enabled, the user can change the dictionary to a private one and specify a list of users with access to such content. Private dictionaries are a paid option. You can read more about it here: [Private dictionaries](https://technical.buildingsmart.org/services/bsdd/private-dictionaries/).

> __Note:__ All of the above can also be done through <a href="https://app.swaggerhub.com/apis/buildingSMART/Dictionaries/v1">the bSDD API</a> interface, meaning it is possible to achieve the same result with a third-party software implementing the bSDD API. We publish the list of <a href="https://technical.buildingsmart.org/resources/software-implementations/?filter_5=bSDD+submit%2Fmanage&amp;mode=any">third-party tools to manage and upload data dictionaries in bSDD</a>.
> 

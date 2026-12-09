<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="NewREQUC.ascx.cs" Inherits="HelpDesk_v1.UserControl.NewREQUC" %>



<script src="../Content/js/sweetalert/JavaScript.js"></script>
<script>
    function onRowDblClick(s, e) {
        const grid = s;
        const rowIndex = e.visibleIndex;
        const uploadedFileID = grid.GetRowKey(rowIndex);
        if (uploadedFileID) {
            const url = `OpenFile.ashx?UploadedFileID=${uploadedFileID}`;
            window.open(url, '_blank');
        }
    }
</script>
<h4 style="margin:0% ; padding:0% ; background-color : gainsboro ">New Request</h4>

<div style="background-color: gainsboro; width: 100%">
     <dx:ASPxButton ID="bSave" runat="server" Text="Save" Font-Size="x-Small" Width="60" Theme="Default" OnClick="bSave_Click">
                                    <Image IconID="save_saveall_16x16">
                                    </Image>
                                </dx:ASPxButton>

                                       <dx:ASPxButton ID="PrintRequest" runat="server" Text="Print" Font-Size="X-Small" Width="60" Theme="Default" OnClick="PrintRequest_Click" CausesValidation="false">
        <Image IconID="print_print_16x16" />
    </dx:ASPxButton>
</div>


<div style="display: flex; justify-content: flex-start; gap: 5px;">

    <dx:ASPxFormLayout runat="server" ID="FormLayout1" CssClass="formLayout" Font-Size="x-Small" Theme="Office365" BackColor="White" Width="80%" Font-Bold="true">

        <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="700" />
        <Items>
            <dx:LayoutGroup Caption="New Request" ColCount="2" GroupBoxDecoration="None" UseDefaultPaddings="false" Paddings-PaddingTop="0">
                <Paddings PaddingTop="0px"></Paddings>
                <GroupBoxStyle>
                    <Caption Font-Bold="true" Font-Size="x-Small" />
                </GroupBoxStyle>
                <Items>
                           <dx:LayoutItem Caption="Requested By :" Paddings-PaddingTop="0px">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer>
                                <dx:ASPxComboBox ID="RequestedbyLst" runat="server" Font-Size="X-Small">
                                    <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                        <RequiredField IsRequired="True"></RequiredField>
                                    </ValidationSettings>
                                </dx:ASPxComboBox>
                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>
                    </dx:LayoutItem>
                    <dx:LayoutItem Caption="Request Type" Paddings-PaddingTop="0px">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer>

                                <dx:ASPxComboBox ID="RequestTypeLst" runat="server" Font-Size="x-Small">
                                    <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                        <RequiredField IsRequired="True"></RequiredField>
                                    </ValidationSettings>
                                </dx:ASPxComboBox>
                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>
                    </dx:LayoutItem>
                    <dx:LayoutItem Caption="priority" Paddings-PaddingTop="0px">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer>
                                <dx:ASPxComboBox ID="PriorityLst" runat="server" Font-Size="x-Small">
                                    <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                        <RequiredField IsRequired="True"></RequiredField>
                                    </ValidationSettings>
                                </dx:ASPxComboBox>
                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>
                    </dx:LayoutItem>
                    <dx:LayoutItem Caption="Title" Width="100%">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer>
                                <dx:ASPxTextBox runat="server" ID="RequestTitleTxt" Height="2pc" Font-Size="x-Small">
                                    <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                        <RequiredField IsRequired="True"></RequiredField>
                                    </ValidationSettings>
                                </dx:ASPxTextBox>
                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>
                    </dx:LayoutItem>
                    <dx:LayoutItem Caption="Description" Width="100%">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer>
                                <dx:ASPxMemo ID="DescriptionTxt" runat="server" Rows="15" Font-Size="x-Small">
                                </dx:ASPxMemo>
                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>
                    </dx:LayoutItem>
                    <dx:LayoutItem Caption="Notes :" Width="100%">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer>
                                <dx:ASPxMemo ID="NotesTxt" runat="server" Rows="5" Font-Size="x-Small">
                                </dx:ASPxMemo>
                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>
                    </dx:LayoutItem>

                    <dx:LayoutItem Caption="" Width="100%">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer>
                                <dx:ASPxLabel ID="ErrorLabel" runat="server" Text="" ForeColor="Red" Font-Size="1pc"></dx:ASPxLabel>
                                <dx:ASPxLabel ID="SuccessLabel" runat="server" Text="" ForeColor="green" Font-Size="1pc"></dx:ASPxLabel>
                                <asp:FileUpload ID="FileUpload" runat="server" AllowMultiple="true" Theme="Default" />
                                <dx:ASPxButton ID="bUpload" runat="server" Text="Attach" OnClick="bUpload_Click" Theme="Default">
                                    <Image IconID="mail_attachment_16x16">
                                    </Image>
                                </dx:ASPxButton>
                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>
                    </dx:LayoutItem>

                    <dx:LayoutItem Caption="Attachments" Width="100%">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer>
                                <dx:ASPxGridView ID="GridViewFiles" runat="server" Theme="SoftOrange" Font-Size="X-Small" AutoGenerateColumns="False" KeyFieldName="UploadedFileID">
                                    <ClientSideEvents RowDblClick="onRowDblClick" />
                                    <Columns>
                                        <dx:GridViewDataTextColumn FieldName="UploadedFileID" Caption="UploadedFileID" Visible="false" />
                                        <dx:GridViewDataTextColumn FieldName="FileName" Caption="File Name" />
                                        <dx:GridViewDataTextColumn FieldName="HashFileName" Caption="Hash File Name" />
                                        <dx:GridViewDataTextColumn FieldName="Extension" Caption="Extension" />
                                       <dx:GridViewDataTextColumn FieldName="CreatedDate" Caption="Created On" >
                                        <PropertiesTextEdit DisplayFormatString="dd/MM/yyyy hh:mm:ss tt" />
                                        </dx:GridViewDataTextColumn>          
                                    </Columns>
                                </dx:ASPxGridView>
                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>
                    </dx:LayoutItem>
                    <dx:LayoutItem Caption="" Width="100%" Paddings-PaddingTop="20px">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer>
                           
                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>
                    </dx:LayoutItem>
                </Items>
            </dx:LayoutGroup>
        </Items>
    </dx:ASPxFormLayout>

    <div style="justify-content: flex-start; gap: 15px;">
        <dx:ASPxFormLayout runat="server" ID="FormLayout2" Font-Size="x-Small" Font-Bold="true" Theme="RedWine" Width="350">

            <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="500" />
            <Items>
                <dx:LayoutGroup Caption="Request" ColCount="1" GroupBoxDecoration="HeadingLine" UseDefaultPaddings="false" >
                    <Paddings PaddingTop="0px"></Paddings>
                    <GroupBoxStyle>
                        <Caption Font-Bold="true" />
                    </GroupBoxStyle>
                    <Items>
                        <dx:LayoutItem Caption="Request NO">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxTextBox ID="RequestNOTxt" runat="server" Font-Size="x-Small" ReadOnly="true" Border-BorderStyle="None" Font-Bold="true">
                                    </dx:ASPxTextBox>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>

                        <dx:LayoutItem Caption="State">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxTextBox ID="StateTxt" runat="server" Font-Size="x-Small" ReadOnly="true" Border-BorderStyle="None" Font-Bold="true">
                                    </dx:ASPxTextBox>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>

                        <dx:LayoutItem Caption="Created By">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxTextBox ID="CreatedbyTxt" runat="server" Font-Size="x-Small" ReadOnly="true" Border-BorderStyle="None" Font-Bold="true">
                                    </dx:ASPxTextBox>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>
                        <dx:LayoutItem Caption="Created On">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxTextBox ID="CreatedOnTxt" runat="server" Font-Size="x-Small" ReadOnly="true" Border-BorderStyle="None" Font-Bold="true">
                                    </dx:ASPxTextBox>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>
                    </Items>
                </dx:LayoutGroup>
            </Items>
        </dx:ASPxFormLayout>
    </div>
</div>

<dx:ASPxFormLayout runat="server" ID="FormLayout3" Font-Size="x-Small" Font-Bold="true" Width="100%">

    <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="500" />
    <Items>
        <dx:LayoutGroup Caption="Request Details" ColCount="1" GroupBoxDecoration="Default" UseDefaultPaddings="false" Paddings-PaddingTop="10">
            <Paddings PaddingTop="0px"></Paddings>
            <GroupBoxStyle>
                <Caption Font-Bold="true" />
            </GroupBoxStyle>
            <Items>
                <dx:LayoutItem Caption="">
                    <LayoutItemNestedControlCollection>
                        <dx:LayoutItemNestedControlContainer>
                            <dx:ASPxGridView ID="GridRequestDetails" runat="server" EnableRowsCache="false" Width="100%"
                                Theme="SoftOrange" Font-Size="x-Small" OnRowInserting="GridRequestDetails_RowInserting"
                                OnRowUpdating="GridRequestDetails_RowUpdating"
                                OnRowDeleting="GridRequestDetails_RowDeleting" KeyFieldName="RequestDetail_ID">
                                <Columns>
                                    <dx:GridViewCommandColumn ShowNewButtonInHeader="true" ShowDeleteButton="true" ShowCancelButton="true" Width="150" />
                                    <dx:GridViewDataTextColumn FieldName="Description" Caption="Description" Width="500">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="Note" Caption="Note" Width="100">
                                    </dx:GridViewDataTextColumn>

                                    <dx:GridViewDataTextColumn FieldName="Createdby" Caption="Createdby" />
                                    <dx:GridViewDataTextColumn FieldName="CreatedOn" Caption="Created On" Width="100" ReadOnly="true">
                                        <PropertiesTextEdit DisplayFormatString="dd/MM/yyyy hh:mm:ss tt" />
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="Modifyby" Caption="Modifyby" />

                                    <dx:GridViewDataTextColumn FieldName="ModifyOn" Caption="Modify On" Width="100" ReadOnly="true">
                                        <PropertiesTextEdit DisplayFormatString="dd/MM/yyyy hh:mm:ss tt" />
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="StateTxt" Caption="State" Width="100">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataCheckColumn Width="20" Caption="IsDone" FieldName="IsDone">
                                    </dx:GridViewDataCheckColumn>
                                </Columns>
                                <Settings VerticalScrollableHeight="594" />
                                <SettingsEditing Mode="Batch" />
                            </dx:ASPxGridView>
                        </dx:LayoutItemNestedControlContainer>
                    </LayoutItemNestedControlCollection>
                </dx:LayoutItem>
            </Items>
        </dx:LayoutGroup>
    </Items>
</dx:ASPxFormLayout>

<dx:ASPxTextBox ID="RequestID" runat="server" Width="170px" ReadOnly="true" Visible="false"></dx:ASPxTextBox>
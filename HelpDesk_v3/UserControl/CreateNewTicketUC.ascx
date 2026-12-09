<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="CreateNewTicketUC.ascx.cs" Inherits="HelpDesk_v1.UserControl.CreateNewTicketUC" %>
<%@ Register Assembly="DevExpress.Web.ASPxHtmlEditor.v21.1, Version=21.1.3.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxHtmlEditor" TagPrefix="dx" %>
<%@ Register TagPrefix="dx" Namespace="DevExpress.Web.ASPxSpellChecker" Assembly="DevExpress.Web.ASPxSpellChecker.v21.1, Version=21.1.3.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" %>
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

<style>
    .msg-box {
    display: block;
    margin: 15px auto;
    padding: 12px 20px;
    width: 85%;
    border-radius: 6px;
    text-align: center;
    font-size: 13px;
    box-shadow: 0 4px 10px rgba(0,0,0,0.1);
}

.msg-info {
    background-color: #e7f3fe;
    color: #0c5460;
    border: 1px solid #b8daff;
}

.msg-success {
    background-color: #d4edda;
    color: #155724;
    border: 1px solid #c3e6cb;
}

.msg-error {
    background-color: #f8d7da;
    color: #721c24;
    border: 1px solid #f5c6cb;
}

.msg-warning {
    background-color: #fff3cd;
    color: #856404;
    border: 1px solid #ffeeba;

}

.msg-danger  { 
    background:#f8d7da; 
    color:#721c24; 
        border: 1px solid #ffeeba;

}
.msg-secondary {
    background: #f1f3f5;
    color: #495057;
      border: 1px solid #ffeeba;
}


</style>
<h4 style="margin:0% ; padding:0% ; background-color : gainsboro ">New Ticket</h4>
<div style="background-color: gainsboro; width: 100%">
       <dx:ASPxButton ID="bSave" runat="server" Text="Save" Font-Size="X-Small" Width="80" Theme="Default" OnClick="bSave_Click">
                                    <Image IconID="save_saveall_16x16">
                                    </Image>
                                </dx:ASPxButton>

       <dx:ASPxButton ID="bSendTicket" runat="server" Text="Send" Font-Size="X-Small" Width="80" Theme="Default" OnClick="bSendTicket_Click" >
                                    <Image IconID="mail_send_16x16">
                                    </Image>
                                </dx:ASPxButton>
         <dx:ASPxButton ID="bPrintTicket" runat="server" Font-Size="X-Small" Text="Print" Width="80" Theme="Default" OnClick="PrintTicket_Click" CausesValidation="false">
                                        <Image IconID="print_print_16x16" />
                                    </dx:ASPxButton>
</div>
    <dx:ASPxLabel ID="MessageTxt" runat="server"
    CssClass="msg-box msg-info"
    Font-Size="Small"
    Font-Bold="true">
</dx:ASPxLabel>
<div style="display: flex; justify-content: flex-start; gap: 25px;">

    <dx:ASPxFormLayout runat="server" ID="FormLayout1" CssClass="formLayout" Font-Size="X-Small" Theme="Office365" BackColor="White" Width="80%" Font-Bold="true">

        <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="700" />
        <Items>
            <dx:LayoutGroup Caption="New Ticket" ColCount="2" GroupBoxDecoration="None" UseDefaultPaddings="false" Paddings-PaddingTop="0">
                <GroupBoxStyle>
                    <Caption Font-Bold="true" Font-Size="Small" />
                </GroupBoxStyle>
                <Items>
                    <dx:LayoutItem Caption="Requested By :" Paddings-PaddingTop="0px" Visible="false">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer>
                                <dx:ASPxTextBox ID="RequestedbyTxt" runat="server" Font-Size="X-Small" ReadOnly="true" Border-BorderStyle="None">
                                    <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                        <RequiredField IsRequired="True"></RequiredField>
                                    </ValidationSettings>
                                </dx:ASPxTextBox>
                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>
                    </dx:LayoutItem>
                    <dx:LayoutItem Caption="Business Unit :" Paddings-PaddingTop="0px">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer>
                                <dx:ASPxComboBox ID="BusinessUnitLst" runat="server" Font-Size="X-Small">
                                    <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                        <RequiredField IsRequired="True"></RequiredField>
                                    </ValidationSettings>
                                </dx:ASPxComboBox>
                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>
                    </dx:LayoutItem>
                    <dx:LayoutItem Caption="Department :">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer>
                                <dx:ASPxComboBox ID="DepartmentLst" runat="server" Font-Size="X-Small">
                                    <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                        <RequiredField IsRequired="True"></RequiredField>
                                    </ValidationSettings>
                                </dx:ASPxComboBox>
                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>
                    </dx:LayoutItem>
                    <dx:LayoutItem Caption="To Department :" Visible="false">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer>
                                <dx:ASPxComboBox ID="ToDepartmentLst" runat="server" Font-Size="X-Small">
                                    <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                        <RequiredField IsRequired="True"></RequiredField>
                                    </ValidationSettings>
                                </dx:ASPxComboBox>
                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>
                    </dx:LayoutItem>
                                    <dx:LayoutItem Caption="Issue Type ">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer>
                             <dx:ASPxComboBox ID="IssueTypeLst" runat="server" Font-Size="X-Small" >
                                       <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                            <RequiredField IsRequired="True"></RequiredField>
                                        </ValidationSettings>
                                    </dx:ASPxComboBox>
                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>
                    </dx:LayoutItem>
                    <dx:LayoutItem Caption="Priority :">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer>
                                <dx:ASPxComboBox ID="PriorityLst" runat="server" Font-Size="X-Small">
                                    <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                        <RequiredField IsRequired="True"></RequiredField>
                                    </ValidationSettings>
                                </dx:ASPxComboBox>
                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>
                    </dx:LayoutItem>
                            <dx:LayoutItem Caption="Category">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer>
                              <dx:ASPxComboBox ID="categoryLst" runat="server" Font-Size="X-Small"   AutoPostBack="true">
                                    <%--    <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                            <RequiredField IsRequired="True"></RequiredField>
                                        </ValidationSettings>--%>
                                    </dx:ASPxComboBox>
                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>
                    </dx:LayoutItem>

                            <dx:LayoutItem Caption="Sub Category">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer>
                             <dx:ASPxComboBox ID="SubCategoryLst" runat="server" Font-Size="X-Small" >
                                    <%--    <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                            <RequiredField IsRequired="True"></RequiredField>
                                        </ValidationSettings>--%>
                                    </dx:ASPxComboBox>
                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>
                    </dx:LayoutItem>

         

                     



                    <dx:LayoutItem Caption="Subject :" Width="100%">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer>
                                <dx:ASPxTextBox runat="server" ID="SubjectTxt" Height="2pc" Font-Size="X-Small">
                                    <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                        <RequiredField IsRequired="True"></RequiredField>
                                    </ValidationSettings>
                                </dx:ASPxTextBox>
                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>
                    </dx:LayoutItem>
                    <dx:LayoutItem Caption="Description :" Width="100%">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer>
                                <dx:ASPxHtmlEditor ID="DescriptionTxt" runat="server" Width="100%" Font-Size="X-Small">
                                    <SettingsHtmlEditing>
                                        <PasteFiltering Attributes="class" />
                                    </SettingsHtmlEditing>
                                    <Settings AllowDesignView="true" AllowHtmlView="False" AllowPreview="true"></Settings>
                                </dx:ASPxHtmlEditor>
                              <asp:TextBox ID="DescriptionTextOutput" Font-Size="X-Small" runat="server" TextMode="MultiLine" Width="100%" Height="300px" Visible="false" ReadOnly="true"></asp:TextBox>
                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>

                        <Paddings PaddingTop="20px"></Paddings>
                    </dx:LayoutItem>

                    <dx:LayoutItem Caption="Notes :" Width="100%" Paddings-PaddingTop="20px">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer>
                                <dx:ASPxMemo ID="NotesTxt" runat="server" Rows="10" Font-Size="X-Small">
                                </dx:ASPxMemo>
                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>

                        <Paddings PaddingTop="20px"></Paddings>
                    </dx:LayoutItem>

                    <dx:LayoutItem Caption="">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer>
                                <div class="row">
                                    <dx:ASPxLabel ID="ErrorLabel" runat="server" Text="" ForeColor="Red" Font-Size="1pc"></dx:ASPxLabel>
                                    <dx:ASPxLabel ID="SuccessLabel" runat="server" Text="" ForeColor="green" Font-Size="1pc"></dx:ASPxLabel>
                                    <asp:FileUpload ID="FileUpload" runat="server" AllowMultiple="true" Theme="Metropolis" />
                                    <%--              <dx:ASPxButton ID="bUpload" runat="server" Text="Attach" OnClick="bUpload_Click" Theme="Metropolis">
                                    <Image IconID="mail_attachment_16x16">
                                    </Image>
                                </dx:ASPxButton>--%>
                                </div>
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
                                        <dx:GridViewDataTextColumn FieldName="CreatedDate" Caption="Created Date" >
                                        <PropertiesTextEdit DisplayFormatString="dd/MM/yyyy hh:mm:ss tt" />
                                        </dx:GridViewDataTextColumn>
                                    </Columns>
                                </dx:ASPxGridView>
                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>
                    </dx:LayoutItem>

                
                </Items>
            </dx:LayoutGroup>
        </Items>
    </dx:ASPxFormLayout>

    <div style="justify-content: flex-start; gap: 35px;">
        <dx:ASPxFormLayout runat="server" ID="formLayout2" CssClass="formLayout2" Font-Size="X-Small" Font-Bold="true" Theme="RedWine" Width="100%" Height="15%">

            <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="500" />
            <Items>
                <dx:LayoutGroup Caption="Ticket Details" ColCount="1" GroupBoxDecoration="HeadingLine" UseDefaultPaddings="false" Paddings-PaddingTop="0">
                    <Paddings PaddingTop="0px"></Paddings>
                    <GroupBoxStyle>
                        <Caption Font-Bold="true" />
                    </GroupBoxStyle>
                    <Items>
                        <dx:LayoutItem Caption="Ticket ID">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxTextBox runat="server" ID="TicketIDTxt" ReadOnly="true" Border-BorderStyle="None" Font-Size="X-Small" Font-Bold="true">
                                        <Border BorderStyle="None"></Border>
                                    </dx:ASPxTextBox>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>
                        <dx:LayoutItem Caption="Ticket NO">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxTextBox runat="server" ID="TicketNOTxt" ReadOnly="true" Border-BorderStyle="None" Font-Size="X-Small" Font-Bold="true">
                                        <Border BorderStyle="None"></Border>
                                    </dx:ASPxTextBox>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>
                        <dx:LayoutItem Caption="State">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxTextBox runat="server" ID="StateTxt" ReadOnly="true" Border-BorderStyle="None" Font-Size="X-Small" Font-Bold="true">
                                        <Border BorderStyle="None"></Border>
                                    </dx:ASPxTextBox>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>
                        <dx:LayoutItem Caption="Created By">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxTextBox runat="server" ID="CreatedByTxt" ReadOnly="true" Border-BorderStyle="None" Font-Size="X-Small" Font-Bold="true">
                                        <Border BorderStyle="None"></Border>
                                    </dx:ASPxTextBox>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>
                        <dx:LayoutItem Caption="Created On">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxTextBox runat="server" ID="CreatedOnTxt" ReadOnly="true" Border-BorderStyle="None" Font-Size="X-Small" Font-Bold="true">
                                        <Border BorderStyle="None"></Border>
                                    </dx:ASPxTextBox>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>
                    </Items>
                </dx:LayoutGroup>
            </Items>
        </dx:ASPxFormLayout>

    </div>
    <dx:ASPxTextBox ID="TxtTicketID" runat="server" Width="170px" ReadOnly="true" Visible="false"></dx:ASPxTextBox>
</div>
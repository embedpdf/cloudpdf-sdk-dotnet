using CloudPDF.Doc;
using CloudPDF.Test.Unit.MockServer;
using CloudPDF.Test.Utils;
using NUnit.Framework;

namespace CloudPDF.Test.Unit.MockServer.Doc.Forms;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class DeleteWidgetTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest_1()
    {
        const string mockResponse = """
            {
              "widget": {
                "kind": "objectNumber",
                "page": {
                  "kind": "objectNumber",
                  "objectNumber": 1
                },
                "objectNumber": 1
              },
              "page": {
                "kind": "objectNumber",
                "objectNumber": 1
              },
              "field": {
                "kind": "text",
                "ref": {
                  "kind": "objectNumber",
                  "objectNumber": 1
                },
                "name": "name",
                "origin": "acroform",
                "readOnly": true,
                "required": true,
                "noExport": true,
                "alternateName": "alternateName",
                "mappingName": "mappingName",
                "valueEntry": {
                  "kind": "none"
                },
                "defaultValueEntry": {
                  "kind": "none"
                },
                "actions": {
                  "keystroke": {
                    "root": {
                      "type": "javascript",
                      "subtype": "subtype",
                      "next": [
                        {
                          "key": "value"
                        },
                        {
                          "key": "value"
                        }
                      ],
                      "script": "script"
                    },
                    "incomplete": true,
                    "warnings": [
                      "cycle-dropped",
                      "cycle-dropped"
                    ]
                  },
                  "format": {
                    "root": {
                      "type": "javascript",
                      "subtype": "subtype",
                      "next": [
                        {
                          "key": "value"
                        },
                        {
                          "key": "value"
                        }
                      ],
                      "script": "script"
                    },
                    "incomplete": true,
                    "warnings": [
                      "cycle-dropped",
                      "cycle-dropped"
                    ]
                  },
                  "validate": {
                    "root": {
                      "type": "javascript",
                      "subtype": "subtype",
                      "next": [
                        {
                          "key": "value"
                        },
                        {
                          "key": "value"
                        }
                      ],
                      "script": "script"
                    },
                    "incomplete": true,
                    "warnings": [
                      "cycle-dropped",
                      "cycle-dropped"
                    ]
                  },
                  "calculate": {
                    "root": {
                      "type": "javascript",
                      "subtype": "subtype",
                      "next": [
                        {
                          "key": "value"
                        },
                        {
                          "key": "value"
                        }
                      ],
                      "script": "script"
                    },
                    "incomplete": true,
                    "warnings": [
                      "cycle-dropped",
                      "cycle-dropped"
                    ]
                  }
                },
                "groupId": "groupId",
                "assignment": {
                  "kind": "group",
                  "groupId": "groupId"
                },
                "lockedBy": {
                  "signatureIndex": 1,
                  "source": "fieldmdp"
                },
                "purpose": "purpose",
                "placeholder": "placeholder",
                "createdBy": "createdBy",
                "createdAt": "2024-01-15T09:30:00.000Z",
                "filledBy": "filledBy",
                "filledByName": "filledByName",
                "filledAt": "2024-01-15T09:30:00.000Z",
                "importedBy": "importedBy",
                "widgets": [
                  {
                    "ref": {
                      "kind": "objectNumber",
                      "page": {
                        "kind": "objectNumber",
                        "objectNumber": 1
                      },
                      "objectNumber": 1
                    },
                    "objectNumber": 1,
                    "page": {
                      "kind": "objectNumber",
                      "objectNumber": 1
                    }
                  },
                  {
                    "ref": {
                      "kind": "objectNumber",
                      "page": {
                        "kind": "objectNumber",
                        "objectNumber": 1
                      },
                      "objectNumber": 1
                    },
                    "objectNumber": 1,
                    "page": {
                      "kind": "objectNumber",
                      "objectNumber": 1
                    }
                  }
                ],
                "value": "value",
                "defaultValue": "defaultValue",
                "maxLength": 1,
                "multiline": true,
                "password": true,
                "comb": true,
                "format": {
                  "kind": "date",
                  "pattern": "pattern"
                }
              },
              "meta": {
                "affectedPages": [
                  {
                    "kind": "objectNumber",
                    "objectNumber": 1
                  },
                  {
                    "kind": "objectNumber",
                    "objectNumber": 1
                  }
                ],
                "cacheDelta": {
                  "previousDocVersion": 1,
                  "docVersion": 1,
                  "annotationsVersion": 1,
                  "formsVersion": 1,
                  "layoutVersion": 1,
                  "metadataVersion": 1,
                  "attachmentsVersion": 1,
                  "outlineVersion": 1,
                  "viewportsVersion": 1,
                  "fontsVersion": 1,
                  "contentsVersion": 1,
                  "layerVersion": 1,
                  "working": true,
                  "pages": [
                    {
                      "page": {
                        "kind": "objectNumber",
                        "objectNumber": 1
                      },
                      "cache": {
                        "contentVersion": 1,
                        "annotationVersion": 1,
                        "widgetVersion": 1
                      }
                    },
                    {
                      "page": {
                        "kind": "objectNumber",
                        "objectNumber": 1
                      },
                      "cache": {
                        "contentVersion": 1,
                        "annotationVersion": 1,
                        "widgetVersion": 1
                      }
                    }
                  ]
                },
                "opId": "opId",
                "undoable": true,
                "missingCharacters": [
                  "missingCharacters",
                  "missingCharacters"
                ],
                "changedFields": [
                  {
                    "kind": "objectNumber",
                    "objectNumber": 1
                  },
                  {
                    "kind": "objectNumber",
                    "objectNumber": 1
                  }
                ],
                "changedWidgets": [
                  {
                    "ref": {
                      "kind": "objectNumber",
                      "page": {
                        "kind": "objectNumber",
                        "objectNumber": 1
                      },
                      "objectNumber": 1
                    },
                    "objectNumber": 1,
                    "page": {
                      "kind": "objectNumber",
                      "objectNumber": 1
                    }
                  },
                  {
                    "ref": {
                      "kind": "objectNumber",
                      "page": {
                        "kind": "objectNumber",
                        "objectNumber": 1
                      },
                      "objectNumber": 1
                    },
                    "objectNumber": 1,
                    "page": {
                      "kind": "objectNumber",
                      "objectNumber": 1
                    }
                  }
                ],
                "redrawnWidgets": [
                  {
                    "ref": {
                      "kind": "objectNumber",
                      "page": {
                        "kind": "objectNumber",
                        "objectNumber": 1
                      },
                      "objectNumber": 1
                    },
                    "objectNumber": 1,
                    "page": {
                      "kind": "objectNumber",
                      "objectNumber": 1
                    }
                  },
                  {
                    "ref": {
                      "kind": "objectNumber",
                      "page": {
                        "kind": "objectNumber",
                        "objectNumber": 1
                      },
                      "objectNumber": 1
                    },
                    "objectNumber": 1,
                    "page": {
                      "kind": "objectNumber",
                      "objectNumber": 1
                    }
                  }
                ]
              }
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/v1/docs/docId/layers/layerName/form/widgets/pageKey/annotationKey")
                    .UsingDelete()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Doc.Forms.DeleteWidgetAsync(
            new DeleteWidgetFormsRequest
            {
                DocId = "docId",
                LayerName = "layerName",
                PageKey = "pageKey",
                AnnotationKey = "annotationKey",
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_2()
    {
        const string mockResponse = """
            {
              "widget": {
                "kind": "objectNumber",
                "page": {
                  "kind": "objectNumber",
                  "objectNumber": 1
                },
                "objectNumber": 1
              },
              "page": {
                "kind": "objectNumber",
                "objectNumber": 1
              },
              "field": {
                "kind": "text",
                "ref": {
                  "kind": "objectNumber",
                  "objectNumber": 1
                },
                "name": "name",
                "origin": "acroform",
                "readOnly": true,
                "required": true,
                "noExport": true,
                "alternateName": "alternateName",
                "mappingName": "mappingName",
                "valueEntry": {
                  "kind": "none"
                },
                "defaultValueEntry": {
                  "kind": "none"
                },
                "actions": {
                  "keystroke": {
                    "incomplete": true,
                    "warnings": [
                      "cycle-dropped"
                    ]
                  },
                  "format": {
                    "incomplete": true,
                    "warnings": [
                      "cycle-dropped"
                    ]
                  },
                  "validate": {
                    "incomplete": true,
                    "warnings": [
                      "cycle-dropped"
                    ]
                  },
                  "calculate": {
                    "incomplete": true,
                    "warnings": [
                      "cycle-dropped"
                    ]
                  }
                },
                "groupId": "groupId",
                "assignment": {
                  "kind": "group",
                  "groupId": "groupId"
                },
                "lockedBy": {
                  "signatureIndex": 1,
                  "source": "fieldmdp"
                },
                "purpose": "purpose",
                "placeholder": "placeholder",
                "createdBy": "createdBy",
                "createdAt": "2024-01-15T09:30:00.000Z",
                "filledBy": "filledBy",
                "filledByName": "filledByName",
                "filledAt": "2024-01-15T09:30:00.000Z",
                "importedBy": "importedBy",
                "widgets": [
                  {
                    "objectNumber": 1
                  }
                ],
                "value": "value",
                "defaultValue": "defaultValue",
                "maxLength": 1,
                "multiline": true,
                "password": true,
                "comb": true,
                "format": {
                  "kind": "date",
                  "pattern": "pattern"
                }
              },
              "meta": {
                "affectedPages": [
                  {
                    "kind": "objectNumber",
                    "objectNumber": 1
                  }
                ],
                "cacheDelta": {
                  "previousDocVersion": 1,
                  "docVersion": 1,
                  "annotationsVersion": 1,
                  "formsVersion": 1,
                  "layoutVersion": 1,
                  "metadataVersion": 1,
                  "attachmentsVersion": 1,
                  "outlineVersion": 1,
                  "viewportsVersion": 1,
                  "fontsVersion": 1,
                  "contentsVersion": 1,
                  "layerVersion": 1,
                  "working": true,
                  "pages": [
                    {
                      "page": {
                        "kind": "objectNumber",
                        "objectNumber": 1
                      },
                      "cache": {
                        "contentVersion": 1,
                        "annotationVersion": 1,
                        "widgetVersion": 1
                      }
                    }
                  ]
                },
                "opId": "opId",
                "undoable": true,
                "missingCharacters": [
                  "missingCharacters"
                ],
                "changedFields": [
                  {
                    "kind": "objectNumber",
                    "objectNumber": 1
                  }
                ],
                "changedWidgets": [
                  {
                    "objectNumber": 1
                  }
                ],
                "redrawnWidgets": [
                  {
                    "objectNumber": 1
                  }
                ]
              }
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/v1/docs/docId/layers/layerName/form/widgets/pageKey/annotationKey")
                    .UsingDelete()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Doc.Forms.DeleteWidgetAsync(
            new DeleteWidgetFormsRequest
            {
                DocId = "docId",
                LayerName = "layerName",
                PageKey = "pageKey",
                AnnotationKey = "annotationKey",
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}

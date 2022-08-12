<template>
  <div>
<<<<<<< HEAD
    <h1>Edit Card</h1>
=======
>>>>>>> a2bafb927f14fc688d940cef1326236b73ce486a
    <div id="QADiv">
      <div class="entry-area">
        <label for="question-area">Question</label>
        <textarea rows="10" max-length="100" v-model="card.question"
        id="question-area" type="text-field" class="form-control"
        placeholder="Question" required autofocus />
      </div>
      <div class="entry-area">
        <label for="answer-area">Answer</label>
        <textarea rows="10" maxlength="150" v-model="card.answer"
        id="question-area" type="text" class="form-control" placeholder="Answer"
        required autofocus />
      </div>
    </div>
    <button v-on:click="submitChanges()">Submit Changes</button>
  </div>
</template>

<script>
import CardService from "../services/CardService.js";
export default {
  data() {
    return {
      card: {
        answer: "",
        question: "",
        cardId: 0,
        deckID: 0,
      },
    };
  },
  methods: {
    submitChanges() {
      CardService.modifyCard(this.card);
    }
  },
  created() {
    CardService.getCard(this.$route.params.id).then((response) => {
      if (response.status == 200) {
        this.card = response.data;
        this.card.cardId = this.$route.params.id;
      }
    });
  },
};
</script>

<style>
#QADiv {
  display: inline-flex;
  justify-content: space-around;
  width: 100vw;
}

.entry-area {
  display: inline-flex;
  flex-grow: 1;
  flex-direction: column;
  margin: 0px, 10rem, 0px, 10rem;
}
</style>